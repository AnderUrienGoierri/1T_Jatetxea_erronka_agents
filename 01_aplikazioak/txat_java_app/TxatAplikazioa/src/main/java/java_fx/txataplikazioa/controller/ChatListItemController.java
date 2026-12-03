package java_fx.txataplikazioa.controller;

import java_fx.txataplikazioa.model.ChatRoom;
import java_fx.txataplikazioa.util.AvatarUtil;
import javafx.fxml.FXML;
import javafx.scene.control.Label;
import javafx.scene.layout.HBox;
import javafx.scene.layout.Region;
import javafx.scene.layout.StackPane;

/**
 * Ezkerreko barran elkarrizketa / kanal bakoitza erakusten duen osagaiaren kontroladorea.
 */
public class ChatListItemController {
    @FXML
    private HBox itemRoot;
    @FXML
    private StackPane avatarCircle;
    @FXML
    private Label avatarInitials;
    @FXML
    private Region statusDot;
    @FXML
    private Label titleLabel;
    @FXML
    private Label timeLabel;
    @FXML
    private Label previewLabel;
    @FXML
    private Label unreadBadge;

    private ChatRoom room;

    public void bind(ChatRoom room, boolean selected, Runnable onSelect) {
        this.room = room;
        String color = room.getAccentColor() != null ? room.getAccentColor() : "#881337";
        avatarCircle.setStyle("-fx-background-color: " + color + ";");

        if (room.getType() == ChatRoom.RoomType.GROUP) {
            avatarInitials.setText("#");
            statusDot.setVisible(false);
            statusDot.setManaged(false);
        } else {
            avatarInitials.setText(AvatarUtil.initials(room.getName()));
            statusDot.setVisible(true);
            statusDot.setManaged(true);
            statusDot.getStyleClass().removeAll("online-dot", "offline-dot");
            statusDot.getStyleClass().add(room.isOnline() ? "online-dot" : "offline-dot");
        }

        titleLabel.setText(room.getName());
        timeLabel.setText(room.getLastTime() != null ? room.getLastTime() : "");

        String preview = (room.getLastMessage() != null && !room.getLastMessage().isBlank())
                ? room.getLastMessage()
                : (room.getSubtitle() != null ? room.getSubtitle() : "");
        previewLabel.setText(preview);

        if (room.getUnreadCount() > 0) {
            unreadBadge.setText(String.valueOf(room.getUnreadCount()));
            unreadBadge.setVisible(true);
            unreadBadge.setManaged(true);
        } else {
            unreadBadge.setVisible(false);
            unreadBadge.setManaged(false);
        }

        setSelected(selected);
        itemRoot.setOnMouseClicked(e -> {
            if (onSelect != null) {
                onSelect.run();
            }
        });
    }

    public void setSelected(boolean selected) {
        itemRoot.getStyleClass().remove("chat-list-item-selected");
        if (selected) {
            itemRoot.getStyleClass().add("chat-list-item-selected");
        }
    }

    public ChatRoom getRoom() {
        return room;
    }
}
