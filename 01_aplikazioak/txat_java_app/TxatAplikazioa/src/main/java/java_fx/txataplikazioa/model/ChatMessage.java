package java_fx.txataplikazioa.model;

/**
 * Txateko mezu baten eredua (taldekoa, pribatua edo sistemako oharra).
 */
public class ChatMessage {
    public enum DeliveryStatus {
        SENT,
        DELIVERED,
        READ
    }

    private String messageId;
    private String roomId;
    private boolean privateMessage;
    private String senderId;
    private String senderName;
    private String senderRole;
    private String targetId;
    private String content;
    private String timestamp; // ISO-8601 edo HH:mm
    private DeliveryStatus status = DeliveryStatus.SENT;
    private boolean systemMessage;

    public ChatMessage() {
    }

    public ChatMessage(String messageId, String roomId, boolean privateMessage,
                       String senderId, String senderName, String senderRole,
                       String targetId, String content, String timestamp) {
        this.messageId = messageId;
        this.roomId = roomId;
        this.privateMessage = privateMessage;
        this.senderId = senderId;
        this.senderName = senderName;
        this.senderRole = senderRole;
        this.targetId = targetId;
        this.content = content;
        this.timestamp = timestamp;
        this.status = DeliveryStatus.DELIVERED;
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

    public boolean isPrivateMessage() {
        return privateMessage;
    }

    public void setPrivateMessage(boolean privateMessage) {
        this.privateMessage = privateMessage;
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

    public DeliveryStatus getStatus() {
        return status;
    }

    public void setStatus(DeliveryStatus status) {
        this.status = status;
    }

    public boolean isSystemMessage() {
        return systemMessage;
    }

    public void setSystemMessage(boolean systemMessage) {
        this.systemMessage = systemMessage;
    }

    public String getShortTime() {
        if (timestamp == null || timestamp.isBlank()) {
            return "";
        }
        int tIdx = timestamp.indexOf('T');
        if (tIdx >= 0 && timestamp.length() >= tIdx + 6) {
            return timestamp.substring(tIdx + 1, tIdx + 6);
        }
        if (timestamp.length() >= 16 && timestamp.charAt(10) == ' ') {
            return timestamp.substring(11, 16);
        }
        return timestamp.length() > 5 ? timestamp.substring(0, 5) : timestamp;
    }
}
