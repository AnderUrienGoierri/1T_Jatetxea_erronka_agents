package java_fx.txataplikazioa.client;

import java_fx.txataplikazioa.model.ChatMessage;
import java_fx.txataplikazioa.model.User;
import java_fx.txataplikazioa.protocol.Packet;

import java.util.List;

/**
 * Zerbitzaritik iristen diren gertaerak UI-ra edo beste bezero-aplikazioetara pasatzeko entzule-interfazea.
 */
public interface MessageListener {
    default void onAuthSuccess(Packet packet) {
    }

    default void onAuthError(String reason) {
    }

    default void onMessageReceived(ChatMessage message) {
    }

    default void onUserListUpdated(List<User> users) {
    }

    default void onHistoryReceived(String roomId, List<ChatMessage> history) {
    }

    default void onTypingReceived(String roomId, String senderId, String senderName, boolean typing) {
    }

    default void onReadReceiptReceived(String roomId, String messageId, String readerId) {
    }

    default void onSystemNotice(String roomId, String notice) {
    }

    default void onDisconnected(String reason) {
    }
}
