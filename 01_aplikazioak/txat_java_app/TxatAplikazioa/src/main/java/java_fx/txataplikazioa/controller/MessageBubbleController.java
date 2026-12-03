package java_fx.txataplikazioa.controller;

import java_fx.txataplikazioa.model.ChatMessage;
import javafx.fxml.FXML;
import javafx.geometry.Pos;
import javafx.scene.control.Label;
import javafx.scene.layout.HBox;
import javafx.scene.layout.VBox;

/**
 * Mezu-burbuila baten kontroladorea (bidalitakoa eskuinean, jasotakoa ezkerrean, sistemakoa erdian).
 */
public class MessageBubbleController {
    @FXML
    private HBox rowContainer;
    @FXML
    private VBox bubbleBox;
    @FXML
    private HBox senderHeader;
    @FXML
    private Label senderNameLabel;
    @FXML
    private Label senderRoleLabel;
    @FXML
    private Label bodyLabel;
    @FXML
    private Label timeLabel;
    @FXML
    private Label statusLabel;

    public void bind(ChatMessage message, boolean mine, boolean showSenderHeader) {
        if (message.isSystemMessage()) {
            rowContainer.setAlignment(Pos.CENTER);
            bubbleBox.getStyleClass().setAll("system-pill");
            senderHeader.setVisible(false);
            senderHeader.setManaged(false);
            bodyLabel.setText(message.getContent());
            bodyLabel.getStyleClass().setAll("system-pill");
            timeLabel.setVisible(false);
            timeLabel.setManaged(false);
            statusLabel.setVisible(false);
            statusLabel.setManaged(false);
            return;
        }

        bodyLabel.setText(message.getContent());
        timeLabel.setText(message.getShortTime());

        if (mine) {
            rowContainer.setAlignment(Pos.CENTER_RIGHT);
            bubbleBox.getStyleClass().setAll("bubble-sent");
            senderHeader.setVisible(false);
            senderHeader.setManaged(false);
            updateDeliveryStatus(message.getStatus());
        } else {
            rowContainer.setAlignment(Pos.CENTER_LEFT);
            bubbleBox.getStyleClass().setAll("bubble-received");
            if (showSenderHeader) {
                senderHeader.setVisible(true);
                senderHeader.setManaged(true);
                senderNameLabel.setText(message.getSenderName() != null ? message.getSenderName() : message.getSenderId());
                if (message.getSenderRole() != null && !message.getSenderRole().isBlank()) {
                    senderRoleLabel.setText(message.getSenderRole());
                    senderRoleLabel.setVisible(true);
                    senderRoleLabel.setManaged(true);
                } else {
                    senderRoleLabel.setVisible(false);
                    senderRoleLabel.setManaged(false);
                }
            } else {
                senderHeader.setVisible(false);
                senderHeader.setManaged(false);
            }
            statusLabel.setText("");
        }
    }

    public void updateDeliveryStatus(ChatMessage.DeliveryStatus status) {
        if (status == null) {
            statusLabel.setText("✓");
            return;
        }
        switch (status) {
            case SENT -> statusLabel.setText("✓");
            case DELIVERED -> statusLabel.setText("✓✓");
            case READ -> {
                statusLabel.setText("✓✓");
                statusLabel.setStyle("-fx-text-fill: #86efac; -fx-font-weight: bold;");
            }
        }
    }
}
