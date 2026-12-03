package java_fx.txataplikazioa.server;

import java_fx.txataplikazioa.service.AuthService;
import java_fx.txataplikazioa.service.HistoryService;

import java.io.IOException;
import java.net.InetAddress;
import java.net.ServerSocket;
import java.net.Socket;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.function.Consumer;

/**
 * 1T Jatetxea TCP Socket Txat Zerbitzari Multi-haria.
 * - `ServerSocket` bidez konexioak onartzen ditu (lehenetsia: 0.0.0.0:5555).
 * - Bezero bakoitza `ExecutorService` hari-multzoko hari dedikatu batean exekutatzen da.
 * - Bai Ubuntu zerbitzari independente gisa, bai JavaFX aplikazioaren barruan (demo moduan) erabil daiteke.
 */
public class TxatZerbitzaria {
    public static final int DEFAULT_PORT = 5555;

    private final int port;
    private final String bindAddress;
    private final RoomManager roomManager;
    private final Consumer<String> logger;

    private ServerSocket serverSocket;
    private ExecutorService clientPool;
    private Thread acceptThread;
    private volatile boolean running;

    public TxatZerbitzaria(int port) {
        this("0.0.0.0", port, System.out::println);
    }

    public TxatZerbitzaria(String bindAddress, int port, Consumer<String> logger) {
        this.bindAddress = bindAddress;
        this.port = port;
        this.logger = logger != null ? logger : System.out::println;
        this.roomManager = new RoomManager(new AuthService(), new HistoryService());
    }

    public synchronized void start() throws IOException {
        if (running) {
            return;
        }
        InetAddress addr = InetAddress.getByName(bindAddress);
        serverSocket = new ServerSocket(port, 50, addr);
        clientPool = Executors.newCachedThreadPool(r -> {
            Thread t = new Thread(r, "TxatClientHandler-" + System.nanoTime());
            t.setDaemon(true);
            return t;
        });
        running = true;

        acceptThread = new Thread(this::acceptLoop, "TxatServer-Accept");
        acceptThread.setDaemon(true);
        acceptThread.start();

        logger.accept("[TxatZerbitzaria] Martxan " + bindAddress + ":" + getActualPort() + " helbidean (TCP/NDJSON).");
    }

    private void acceptLoop() {
        while (running) {
            try {
                Socket clientSocket = serverSocket.accept();
                logger.accept("[TxatZerbitzaria] Konexio berria: " + clientSocket.getRemoteSocketAddress());
                clientPool.submit(new ClientHandler(clientSocket, roomManager));
            } catch (IOException ex) {
                if (running) {
                    logger.accept("[TxatZerbitzaria] Errorea konexioa onartzean: " + ex.getMessage());
                }
            }
        }
    }

    public synchronized void stop() {
        if (!running) {
            return;
        }
        running = false;
        try {
            if (serverSocket != null && !serverSocket.isClosed()) {
                serverSocket.close();
            }
        } catch (IOException ignored) {
        }
        if (clientPool != null) {
            clientPool.shutdownNow();
        }
        logger.accept("[TxatZerbitzaria] Zerbitzaria geldituta.");
    }

    public boolean isRunning() {
        return running;
    }

    public int getActualPort() {
        return serverSocket != null ? serverSocket.getLocalPort() : port;
    }

    public RoomManager getRoomManager() {
        return roomManager;
    }
}
