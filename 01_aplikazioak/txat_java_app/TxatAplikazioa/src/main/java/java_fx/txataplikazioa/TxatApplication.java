package java_fx.txataplikazioa;

import java_fx.txataplikazioa.client.MessageListener;
import java_fx.txataplikazioa.client.TxatBezeroa;
import java_fx.txataplikazioa.protocol.Packet;
import java_fx.txataplikazioa.server.TxatZerbitzaria;
import java_fx.txataplikazioa.util.SceneManager;
import java_fx.txataplikazioa.util.ValidationUtil;
import javafx.application.Application;
import javafx.application.Platform;
import javafx.stage.Stage;

import java.util.Map;

/**
 * 1T Jatetxea Txat Aplikazioaren JavaFX sarrera-klase nagusia.
 *
 * Beste aplikazioetatik (TPV, KDS, BDS, Biltegia, Admin) saio-hasiera automatikoarekin
 * irekitzeko parametroak onartzen ditu:
 *   --host=192.168.10.20 --port=5555 --user=mikel_zerb --pass=1001
 */
public class TxatApplication extends Application {
    private SceneManager sceneManager;

    @Override
    public void start(Stage stage) {
        sceneManager = new SceneManager(stage);
        stage.setOnCloseRequest(event -> sceneManager.shutdownAll());

        Map<String, String> params = getParameters().getNamed();
        String host = params.getOrDefault("host", "127.0.0.1");
        int port = ValidationUtil.parsePortOrDefault(params.get("port"), TxatZerbitzaria.DEFAULT_PORT);
        String user = params.get("user");
        String pass = params.get("pass");

        sceneManager.setServerHost(host);
        sceneManager.setServerPort(port);

        if (user != null && !user.isBlank() && pass != null && !pass.isBlank()) {
            autoLogin1T(host, port, user, pass);
        } else {
            sceneManager.showModeSelect();
        }
    }

    private void autoLogin1T(String host, int port, String username, String password) {
        TxatBezeroa client = new TxatBezeroa();
        client.setListener(new MessageListener() {
            @Override
            public void onAuthSuccess(Packet packet) {
                Platform.runLater(() -> sceneManager.showChatMain(client, packet));
            }

            @Override
            public void onAuthError(String reason) {
                client.disconnect();
                Platform.runLater(() -> sceneManager.showLogin1T());
            }

            @Override
            public void onDisconnected(String reason) {
                Platform.runLater(() -> {
                    if (sceneManager.getActiveClient() == null) {
                        sceneManager.showModeSelect();
                    }
                });
            }
        });

        Thread connectThread = new Thread(() -> {
            try {
                client.connect(host, port);
                client.authenticate1T(username, password);
            } catch (Exception ex) {
                Platform.runLater(() -> sceneManager.showModeSelect());
            }
        }, "Txat-AutoLogin");
        connectThread.setDaemon(true);
        connectThread.start();
    }

    @Override
    public void stop() {
        if (sceneManager != null) {
            sceneManager.shutdownAll();
        }
    }

    public static void main(String[] args) {
        launch(args);
    }
}
