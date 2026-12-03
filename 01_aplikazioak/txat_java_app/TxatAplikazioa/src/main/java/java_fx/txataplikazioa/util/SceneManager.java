package java_fx.txataplikazioa.util;

import java_fx.txataplikazioa.client.TxatBezeroa;
import java_fx.txataplikazioa.controller.ChatMainController;
import java_fx.txataplikazioa.model.AppMode;
import java_fx.txataplikazioa.protocol.Packet;
import java_fx.txataplikazioa.server.TxatZerbitzaria;
import javafx.fxml.FXMLLoader;
import javafx.scene.Parent;
import javafx.scene.Scene;
import javafx.stage.Stage;

import java.io.IOException;
import java.net.URL;
import java.util.List;

/**
 * Pantaila-aldaketak, 1T Jatetxea gai-aldaketak (Argia / Iluna),
 * TCP konexioaren egoera eta aukerako zerbitzari lokala kudeatzen ditu.
 */
public class SceneManager {
    private static final String BASE_PATH = "/java_fx/txataplikazioa/";

    private final Stage stage;
    private String serverHost = "127.0.0.1";
    private int serverPort = TxatZerbitzaria.DEFAULT_PORT;
    private boolean darkMode = false;

    private TxatZerbitzaria localServer;
    private TxatBezeroa activeClient;

    public SceneManager(Stage stage) {
        this.stage = stage;
    }

    public Stage getStage() {
        return stage;
    }

    public String getServerHost() {
        return serverHost;
    }

    public void setServerHost(String serverHost) {
        if (ValidationUtil.isValidHost(serverHost)) {
            this.serverHost = serverHost.trim();
        }
    }

    public int getServerPort() {
        return serverPort;
    }

    public void setServerPort(int serverPort) {
        if (serverPort >= 1 && serverPort <= 65535) {
            this.serverPort = serverPort;
        }
    }

    public boolean isDarkMode() {
        return darkMode;
    }

    public void toggleTheme() {
        darkMode = !darkMode;
        if (stage.getScene() != null) {
            applyStylesheets(stage.getScene());
        }
    }

    public boolean isLocalServerRunning() {
        return localServer != null && localServer.isRunning();
    }

    public void startLocalServer(int port) throws IOException {
        if (isLocalServerRunning()) {
            return;
        }
        localServer = new TxatZerbitzaria("0.0.0.0", port, System.out::println);
        localServer.start();
    }

    public void stopLocalServer() {
        if (localServer != null) {
            localServer.stop();
            localServer = null;
        }
    }

    public TxatBezeroa getActiveClient() {
        return activeClient;
    }

    public void setActiveClient(TxatBezeroa activeClient) {
        this.activeClient = activeClient;
    }

    public void disconnectClient() {
        if (activeClient != null) {
            activeClient.setListener(null);
            activeClient.disconnect();
            activeClient = null;
        }
    }

    public void shutdownAll() {
        disconnectClient();
        stopLocalServer();
    }

    public void showModeSelect() {
        disconnectClient();
        loadView("fxml/mode-select-view.fxml", "1T Jatetxea · Txat Zentrala", 960, 680, null);
    }

    public void showLogin1T() {
        disconnectClient();
        loadView("fxml/login-1t-view.fxml", "1T Jatetxea · Langile Saio-Hasiera", 920, 640, null);
    }

    public void showLoginOpen() {
        disconnectClient();
        loadView("fxml/login-open-view.fxml", "Txat Irekia · Sare Lokala", 920, 640, null);
    }

    public void showChatMain(TxatBezeroa client, Packet authOkPacket) {
        this.activeClient = client;
        String title = authOkPacket.getMode() == AppMode.JATETXEA_1T
                ? "1T Jatetxea · Barne Txata (" + authOkPacket.getUser().getDisplayName() + ")"
                : "Txat Irekia (" + authOkPacket.getUser().getDisplayName() + ")";

        FXMLLoader loader = loadView("fxml/chat-main-view.fxml", title, 1140, 740, authOkPacket.getMode());
        if (loader != null) {
            ChatMainController controller = loader.getController();
            controller.initializeSession(this, client, authOkPacket);
        }
    }

    private FXMLLoader loadView(String fxmlRelative, String title, double width, double height, AppMode mode) {
        try {
            URL url = getClass().getResource(BASE_PATH + fxmlRelative);
            if (url == null) {
                throw new IllegalStateException("FXML fitxategia ez da aurkitu: " + fxmlRelative);
            }
            FXMLLoader loader = new FXMLLoader(url);
            Parent root = loader.load();

            Object controller = loader.getController();
            if (controller instanceof SceneAware aware) {
                aware.setSceneManager(this);
            }

            if (mode == AppMode.OPEN && !root.getStyleClass().contains("mode-open")) {
                root.getStyleClass().add("mode-open");
            }

            Scene scene = stage.getScene();
            if (scene == null) {
                scene = new Scene(root, width, height);
                stage.setScene(scene);
            } else {
                scene.setRoot(root);
            }
            applyStylesheets(scene);
            stage.setTitle(title);
            stage.setMinWidth(820);
            stage.setMinHeight(580);
            if (!stage.isShowing()) {
                stage.show();
            }
            return loader;
        } catch (IOException ex) {
            throw new RuntimeException("Errorea FXML kargatzean (" + fxmlRelative + "): " + ex.getMessage(), ex);
        }
    }

    public void applyStylesheets(Scene scene) {
        List<String> sheets = scene.getStylesheets();
        sheets.clear();
        String themeFile = darkMode ? "css/theme-dark.css" : "css/theme-light.css";
        addSheet(sheets, "css/base.css");
        addSheet(sheets, themeFile);
        addSheet(sheets, "css/chat-components.css");
    }

    private void addSheet(List<String> sheets, String relative) {
        URL url = getClass().getResource(BASE_PATH + relative);
        if (url != null) {
            sheets.add(url.toExternalForm());
        }
    }

    /**
     * Kontroladoreek SceneManager jasotzeko interfaze sinplea.
     */
    public interface SceneAware {
        void setSceneManager(SceneManager sceneManager);
    }
}
