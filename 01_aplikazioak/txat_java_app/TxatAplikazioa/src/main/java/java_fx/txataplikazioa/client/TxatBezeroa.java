package java_fx.txataplikazioa.client;

import java_fx.txataplikazioa.model.AppMode;
import java_fx.txataplikazioa.model.ChatMessage;
import java_fx.txataplikazioa.model.User;
import java_fx.txataplikazioa.protocol.JsonCodec;
import java_fx.txataplikazioa.protocol.Packet;
import java_fx.txataplikazioa.protocol.PacketType;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.PrintWriter;
import java.net.InetSocketAddress;
import java.net.Socket;
import java.nio.charset.StandardCharsets;
import java.util.Collections;
import java.util.List;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

/**
 * TCP Socket bezeroa hari dedikatuarekin:
 * - Irakurketa-haria (`SocketListenerThread`): zerbitzariko NDJSON lerroak atzeko planoan entzuten ditu.
 * - Bidalketa-haria (`sendExecutor`): idazketa guztiak asinkronoki egiten ditu UI haria ez blokeatzeko.
 */
public class TxatBezeroa {
    private static final int CONNECT_TIMEOUT_MS = 4000;

    private final Object writeLock = new Object();
    private Socket socket;
    private BufferedReader in;
    private PrintWriter out;
    private ExecutorService sendExecutor;
    private Thread listenerThread;

    private volatile boolean connected;
    private volatile MessageListener listener;

    private String host;
    private int port;
    private AppMode mode;
    private User currentUser;
    private List<String> allowedRooms = Collections.emptyList();

    public void setListener(MessageListener listener) {
        this.listener = listener;
    }

    public synchronized void connect(String host, int port) throws IOException {
        if (connected) {
            disconnect();
        }
        this.host = host;
        this.port = port;

        socket = new Socket();
        socket.connect(new InetSocketAddress(host, port), CONNECT_TIMEOUT_MS);
        socket.setTcpNoDelay(true);

        in = new BufferedReader(new InputStreamReader(socket.getInputStream(), StandardCharsets.UTF_8));
        out = new PrintWriter(new OutputStreamWriter(socket.getOutputStream(), StandardCharsets.UTF_8), true);
        connected = true;

        sendExecutor = Executors.newSingleThreadExecutor(r -> {
            Thread t = new Thread(r, "TxatClient-Sender");
            t.setDaemon(true);
            return t;
        });

        listenerThread = new Thread(this::listenLoop, "TxatClient-Listener");
        listenerThread.setDaemon(true);
        listenerThread.start();
    }

    private void listenLoop() {
        String disconnectReason = "Zerbitzariarekin konexioa itxi da.";
        try {
            String line;
            while (connected && (line = in.readLine()) != null) {
                Packet packet = JsonCodec.decode(line);
                if (packet == null || packet.getType() == null) {
                    continue;
                }
                dispatchPacket(packet);
            }
        } catch (IOException ex) {
            if (connected) {
                disconnectReason = "Konexioa eten da: " + ex.getMessage();
            }
        } finally {
            boolean wasConnected = connected;
            connected = false;
            closeResourcesQuietly();
            if (wasConnected && listener != null) {
                listener.onDisconnected(disconnectReason);
            }
        }
    }

    private void dispatchPacket(Packet packet) {
        MessageListener l = this.listener;
        switch (packet.getType()) {
            case AUTH_OK -> {
                this.mode = packet.getMode();
                this.currentUser = packet.getUser();
                this.allowedRooms = packet.getAllowedRooms() != null ? packet.getAllowedRooms() : Collections.emptyList();
                if (l != null) {
                    l.onAuthSuccess(packet);
                }
            }
            case AUTH_ERROR -> {
                if (l != null) {
                    l.onAuthError(packet.getErrorMessage() != null ? packet.getErrorMessage() : "Autentifikazio errorea.");
                }
            }
            case MSG_GROUP, MSG_PRIVATE -> {
                ChatMessage cm = new ChatMessage(
                        packet.getMessageId(),
                        packet.getRoomId() != null ? packet.getRoomId() : packet.getTargetId(),
                        packet.getType() == PacketType.MSG_PRIVATE,
                        packet.getSenderId(),
                        packet.getSenderName(),
                        packet.getSenderRole(),
                        packet.getTargetId(),
                        packet.getContent(),
                        packet.getTimestamp()
                );
                if (l != null) {
                    l.onMessageReceived(cm);
                }
            }
            case USER_LIST -> {
                if (l != null && packet.getUsers() != null) {
                    l.onUserListUpdated(packet.getUsers());
                }
            }
            case HISTORY_RES -> {
                if (l != null) {
                    List<ChatMessage> history = packet.getHistory() != null ? packet.getHistory() : Collections.emptyList();
                    l.onHistoryReceived(packet.getRoomId(), history);
                }
            }
            case TYPING -> {
                if (l != null) {
                    l.onTypingReceived(packet.getRoomId(), packet.getSenderId(), packet.getSenderName(), packet.isTyping());
                }
            }
            case READ_RECEIPT -> {
                if (l != null) {
                    l.onReadReceiptReceived(packet.getRoomId(), packet.getMessageId(), packet.getSenderId());
                }
            }
            case SYSTEM_NOTICE -> {
                if (l != null) {
                    l.onSystemNotice(packet.getRoomId(), packet.getContent());
                }
            }
            default -> {
            }
        }
    }

    public void authenticate1T(String username, String password) {
        Packet p = new Packet(PacketType.AUTH_1T);
        p.setMode(AppMode.JATETXEA_1T);
        p.setUsername(username);
        p.setPassword(password);
        sendPacket(p);
    }

    public void authenticateOpen(String phone, String displayName, String avatarColor) {
        Packet p = new Packet(PacketType.AUTH_OPEN);
        p.setMode(AppMode.OPEN);
        p.setPhone(phone);
        p.setDisplayName(displayName);
        p.setAvatarColor(avatarColor);
        sendPacket(p);
    }

    public void sendGroupMessage(String roomId, String content) {
        Packet p = new Packet(PacketType.MSG_GROUP);
        p.setMode(mode);
        p.setMessageId(Packet.newMessageId());
        p.setRoomId(roomId);
        p.setTargetId(roomId);
        p.setContent(content);
        sendPacket(p);
    }

    public void sendPrivateMessage(String targetUserId, String content) {
        Packet p = new Packet(PacketType.MSG_PRIVATE);
        p.setMode(mode);
        p.setMessageId(Packet.newMessageId());
        p.setTargetId(targetUserId);
        p.setContent(content);
        sendPacket(p);
    }

    public void requestHistory(String roomId) {
        Packet p = new Packet(PacketType.HISTORY_REQ);
        p.setMode(mode);
        p.setRoomId(roomId);
        sendPacket(p);
    }

    public void sendTyping(String roomId, String targetUserId, boolean typing) {
        Packet p = new Packet(PacketType.TYPING);
        p.setMode(mode);
        p.setRoomId(roomId);
        p.setTargetId(targetUserId);
        p.setTyping(typing);
        sendPacket(p);
    }

    public void sendReadReceipt(String roomId, String messageId, String originalSenderId) {
        Packet p = new Packet(PacketType.READ_RECEIPT);
        p.setMode(mode);
        p.setRoomId(roomId);
        p.setMessageId(messageId);
        p.setTargetId(originalSenderId);
        sendPacket(p);
    }

    public void sendPacket(Packet packet) {
        if (!connected || sendExecutor == null || sendExecutor.isShutdown()) {
            return;
        }
        sendExecutor.submit(() -> {
            synchronized (writeLock) {
                if (out != null && connected) {
                    out.println(JsonCodec.encode(packet));
                }
            }
        });
    }

    public synchronized void disconnect() {
        if (!connected) {
            return;
        }
        try {
            synchronized (writeLock) {
                if (out != null) {
                    out.println(JsonCodec.encode(new Packet(PacketType.DISCONNECT)));
                }
            }
        } catch (Exception ignored) {
        }
        connected = false;
        closeResourcesQuietly();
    }

    private void closeResourcesQuietly() {
        if (sendExecutor != null && !sendExecutor.isShutdown()) {
            sendExecutor.shutdownNow();
        }
        try {
            if (socket != null && !socket.isClosed()) {
                socket.close();
            }
        } catch (IOException ignored) {
        }
    }

    public boolean isConnected() {
        return connected;
    }

    public String getHost() {
        return host;
    }

    public int getPort() {
        return port;
    }

    public AppMode getMode() {
        return mode;
    }

    public User getCurrentUser() {
        return currentUser;
    }

    public List<String> getAllowedRooms() {
        return allowedRooms;
    }
}
