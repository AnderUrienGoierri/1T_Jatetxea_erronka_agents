package java_fx.txataplikazioa;

import java_fx.txataplikazioa.client.MessageListener;
import java_fx.txataplikazioa.client.TxatBezeroa;
import java_fx.txataplikazioa.protocol.Packet;
import java_fx.txataplikazioa.util.SceneManager;
import javafx.application.Platform;
import javafx.stage.Stage;

/**
 * 1T Jatetxeko beste JavaFX aplikazioetan (Admin, Sukaldea KDS, Barra BDS, Biltegia)
 * txata leiho barneratu gisa irekitzeko API publikoa.
 *
 * Adibidea beste aplikazio batetik:
 *   TxatEmbed.openChatWindow("192.168.10.20", 5555, "ainhoa_chef", "3001");
 */
public final class TxatEmbed {
    private TxatEmbed() {
    }

    /**
     * Txat leihoa irekitzen du eta zuzenean 1T erabiltzailearen kredentzialekin saioa hasten du.
     */
    public static Stage openChatWindow(String serverHost, int serverPort, String username, String passwordOrPin) {
        Stage chatStage = new Stage();
        SceneManager manager = new SceneManager(chatStage);
        manager.setServerHost(serverHost);
        manager.setServerPort(serverPort);
        chatStage.setOnCloseRequest(e -> manager.disconnectClient());

        if (username != null && !username.isBlank() && passwordOrPin != null && !passwordOrPin.isBlank()) {
            TxatBezeroa client = new TxatBezeroa();
            client.setListener(new MessageListener() {
                @Override
                public void onAuthSuccess(Packet packet) {
                    Platform.runLater(() -> manager.showChatMain(client, packet));
                }

                @Override
                public void onAuthError(String reason) {
                    client.disconnect();
                    Platform.runLater(manager::showLogin1T);
                }
            });

            Thread t = new Thread(() -> {
                try {
                    client.connect(serverHost, serverPort);
                    client.authenticate1T(username, passwordOrPin);
                } catch (Exception ex) {
                    Platform.runLater(manager::showLogin1T);
                }
            }, "TxatEmbed-Connect");
            t.setDaemon(true);
            t.start();
        } else {
            manager.showLogin1T();
        }
        return chatStage;
    }

    /**
     * Modu hautaketa pantaila irekitzen du bigarren mailako leiho batean.
     */
    public static Stage openModeSelectorWindow(String serverHost, int serverPort) {
        Stage chatStage = new Stage();
        SceneManager manager = new SceneManager(chatStage);
        manager.setServerHost(serverHost);
        manager.setServerPort(serverPort);
        chatStage.setOnCloseRequest(e -> manager.disconnectClient());
        manager.showModeSelect();
        return chatStage;
    }
}
