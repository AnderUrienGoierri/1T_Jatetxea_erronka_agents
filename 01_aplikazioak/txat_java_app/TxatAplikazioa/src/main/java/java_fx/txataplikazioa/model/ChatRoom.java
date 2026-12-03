package java_fx.txataplikazioa.model;

import java.util.Objects;

/**
 * Elkarrizketa edo gela baten eredua (talde-kanala edo 1-1 pribatua).
 */
public class ChatRoom {
    public enum RoomType {
        GROUP,
        PRIVATE
    }

    private String id;          // adib. OROKORRA, SUKALDARIAK edo DM:ainhoa_chef:mikel_zerb
    private String name;
    private String subtitle;
    private RoomType type;
    private String peerUserId;  // PRIVATE motakoa bada, beste erabiltzailearen IDa
    private String accentColor;
    private String lastMessage;
    private String lastTime;
    private int unreadCount;
    private boolean online;

    public ChatRoom() {
    }

    public ChatRoom(String id, String name, String subtitle, RoomType type, String peerUserId, String accentColor) {
        this.id = id;
        this.name = name;
        this.subtitle = subtitle;
        this.type = type;
        this.peerUserId = peerUserId;
        this.accentColor = accentColor;
    }

    public static String buildPrivateRoomId(String userA, String userB) {
        if (userA == null || userB == null) {
            return "DM:unknown";
        }
        String a = userA.trim().toLowerCase();
        String b = userB.trim().toLowerCase();
        return a.compareTo(b) <= 0 ? "DM:" + a + ":" + b : "DM:" + b + ":" + a;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getSubtitle() {
        return subtitle;
    }

    public void setSubtitle(String subtitle) {
        this.subtitle = subtitle;
    }

    public RoomType getType() {
        return type;
    }

    public void setType(RoomType type) {
        this.type = type;
    }

    public String getPeerUserId() {
        return peerUserId;
    }

    public void setPeerUserId(String peerUserId) {
        this.peerUserId = peerUserId;
    }

    public String getAccentColor() {
        return accentColor;
    }

    public void setAccentColor(String accentColor) {
        this.accentColor = accentColor;
    }

    public String getLastMessage() {
        return lastMessage;
    }

    public void setLastMessage(String lastMessage) {
        this.lastMessage = lastMessage;
    }

    public String getLastTime() {
        return lastTime;
    }

    public void setLastTime(String lastTime) {
        this.lastTime = lastTime;
    }

    public int getUnreadCount() {
        return unreadCount;
    }

    public void setUnreadCount(int unreadCount) {
        this.unreadCount = unreadCount;
    }

    public void incrementUnread() {
        this.unreadCount++;
    }

    public boolean isOnline() {
        return online;
    }

    public void setOnline(boolean online) {
        this.online = online;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ChatRoom chatRoom)) return false;
        return Objects.equals(id, chatRoom.id);
    }

    @Override
    public int hashCode() {
        return Objects.hash(id);
    }
}
