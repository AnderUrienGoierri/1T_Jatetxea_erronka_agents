package java_fx.txataplikazioa.protocol;

import java_fx.txataplikazioa.model.AppMode;
import java_fx.txataplikazioa.model.ChatMessage;
import java_fx.txataplikazioa.model.User;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.UUID;

/**
 * TCP socket bidez lerro bakarreko JSON (NDJSON) gisa trukatzen den pakete unibertsala.
 */
public class Packet {
    private static final DateTimeFormatter ISO_FORMAT = DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss");

    private PacketType type;
    private AppMode mode;

    // Autentifikazio eremuak
    private String username;
    private String password;
    private String phone;
    private String displayName;
    private String avatarColor;
    private String errorMessage;

    // Mezu eta bideratze eremuak
    private String messageId;
    private String roomId;
    private String senderId;
    private String senderName;
    private String senderRole;
    private String targetId;
    private String content;
    private String timestamp;
    private boolean typing;

    // Zerbitzariko erantzun-datuak
    private User user;
    private List<String> allowedRooms;
    private List<User> users;
    private List<ChatMessage> history;

    public Packet() {
        this.timestamp = LocalDateTime.now().format(ISO_FORMAT);
    }

    public Packet(PacketType type) {
        this();
        this.type = type;
    }

    public static String newMessageId() {
        return "msg-" + UUID.randomUUID().toString().substring(0, 8);
    }

    public static String nowTimestamp() {
        return LocalDateTime.now().format(ISO_FORMAT);
    }

    public PacketType getType() {
        return type;
    }

    public void setType(PacketType type) {
        this.type = type;
    }

    public AppMode getMode() {
        return mode;
    }

    public void setMode(AppMode mode) {
        this.mode = mode;
    }

    public String getUsername() {
        return username;
    }

    public void setUsername(String username) {
        this.username = username;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getDisplayName() {
        return displayName;
    }

    public void setDisplayName(String displayName) {
        this.displayName = displayName;
    }

    public String getAvatarColor() {
        return avatarColor;
    }

    public void setAvatarColor(String avatarColor) {
        this.avatarColor = avatarColor;
    }

    public String getErrorMessage() {
        return errorMessage;
    }

    public void setErrorMessage(String errorMessage) {
        this.errorMessage = errorMessage;
    }

    public String getMessageId() {
        return messageId;
    }

    public void setMessageId(String messageId) {
        this.messageId = messageId;
    }

    public String getRoomId() {
        return roomId;
    }

    public void setRoomId(String roomId) {
        this.roomId = roomId;
    }

    public String getSenderId() {
        return senderId;
    }

    public void setSenderId(String senderId) {
        this.senderId = senderId;
    }

    public String getSenderName() {
        return senderName;
    }

    public void setSenderName(String senderName) {
        this.senderName = senderName;
    }

    public String getSenderRole() {
        return senderRole;
    }

    public void setSenderRole(String senderRole) {
        this.senderRole = senderRole;
    }

    public String getTargetId() {
        return targetId;
    }

    public void setTargetId(String targetId) {
        this.targetId = targetId;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public String getTimestamp() {
        return timestamp;
    }

    public void setTimestamp(String timestamp) {
        this.timestamp = timestamp;
    }

    public boolean isTyping() {
        return typing;
    }

    public void setTyping(boolean typing) {
        this.typing = typing;
    }

    public User getUser() {
        return user;
    }

    public void setUser(User user) {
        this.user = user;
    }

    public List<String> getAllowedRooms() {
        return allowedRooms;
    }

    public void setAllowedRooms(List<String> allowedRooms) {
        this.allowedRooms = allowedRooms;
    }

    public List<User> getUsers() {
        return users;
    }

    public void setUsers(List<User> users) {
        this.users = users;
    }

    public List<ChatMessage> getHistory() {
        return history;
    }

    public void setHistory(List<ChatMessage> history) {
        this.history = history;
    }
}
