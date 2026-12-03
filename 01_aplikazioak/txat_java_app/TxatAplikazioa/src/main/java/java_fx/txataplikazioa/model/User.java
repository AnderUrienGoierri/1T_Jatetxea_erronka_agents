package java_fx.txataplikazioa.model;

import java.util.Objects;

/**
 * Txat sistemako erabiltzailearen eredua (1T langilea edo Bertsio Irekiko kontaktua).
 */
public class User {
    private int dbId;
    private String id;           // username (1T) edo telefono normalizatua (OPEN)
    private String displayName;  // Izena eta abizena edo ezizena
    private String phone;
    private String role;         // Zerbitzaria, Sukaldaria, Barrakoa, Biltegikoa, AdminIT, Kudeatzailea...
    private String department;   // Jantokia, Sukaldea, Barra, Biltegia, Sistemak_IT, Zuzendaritza...
    private String position;     // Kargua
    private String avatarColor;
    private boolean online;

    public User() {
    }

    public User(int dbId, String id, String displayName, String phone,
                String role, String department, String position, String avatarColor, boolean online) {
        this.dbId = dbId;
        this.id = id;
        this.displayName = displayName;
        this.phone = phone;
        this.role = role;
        this.department = department;
        this.position = position;
        this.avatarColor = avatarColor;
        this.online = online;
    }

    public int getDbId() {
        return dbId;
    }

    public void setDbId(int dbId) {
        this.dbId = dbId;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getDisplayName() {
        return displayName;
    }

    public void setDisplayName(String displayName) {
        this.displayName = displayName;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getRole() {
        return role;
    }

    public void setRole(String role) {
        this.role = role;
    }

    public String getDepartment() {
        return department;
    }

    public void setDepartment(String department) {
        this.department = department;
    }

    public String getPosition() {
        return position;
    }

    public void setPosition(String position) {
        this.position = position;
    }

    public String getAvatarColor() {
        return avatarColor;
    }

    public void setAvatarColor(String avatarColor) {
        this.avatarColor = avatarColor;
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
        if (!(o instanceof User user)) return false;
        return Objects.equals(id, user.id);
    }

    @Override
    public int hashCode() {
        return Objects.hash(id);
    }
}
