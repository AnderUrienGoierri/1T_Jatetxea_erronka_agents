package java_fx.txataplikazioa.server;

import java_fx.txataplikazioa.util.ValidationUtil;

import java.io.IOException;
import java.util.concurrent.CountDownLatch;

/**
 * Ubuntu makinan edo terminalean txat-zerbitzaria modu independentean abiarazteko klasea.
 * Erabilera:
 *   java -jar txat-zerbitzaria-server.jar [portua] [bind-ip]
 * Adibidea:
 *   java -jar txat-zerbitzaria-server.jar 5555 0.0.0.0
 */
public class TxatZerbitzariaMain {
    public static void main(String[] args) {
        int port = TxatZerbitzaria.DEFAULT_PORT;
        String bindHost = "0.0.0.0";

        if (args.length >= 1) {
            port = ValidationUtil.parsePortOrDefault(args[0], TxatZerbitzaria.DEFAULT_PORT);
        } else {
            String envPort = System.getenv("TXAT_PORT");
            if (envPort != null) {
                port = ValidationUtil.parsePortOrDefault(envPort, TxatZerbitzaria.DEFAULT_PORT);
            }
        }
        if (args.length >= 2 && !args[1].isBlank()) {
            bindHost = args[1].trim();
        }

        TxatZerbitzaria server = new TxatZerbitzaria(bindHost, port, System.out::println);
        CountDownLatch shutdownLatch = new CountDownLatch(1);

        Runtime.getRuntime().addShutdownHook(new Thread(() -> {
            server.stop();
            shutdownLatch.countDown();
        }, "TxatServer-Shutdown"));

        try {
            System.out.println("=========================================================");
            System.out.println("  1T JATETXEA - TCP SOCKET TXAT ZERBITZARIA (Multi-haria)");
            System.out.println("=========================================================");
            server.start();
            System.out.println("Gelditzeko sakatu Ctrl+C...");
            shutdownLatch.await();
        } catch (IOException ex) {
            System.err.println("Ezin izan da zerbitzaria abiarazi " + port + " portuan: " + ex.getMessage());
            System.exit(1);
        } catch (InterruptedException ex) {
            Thread.currentThread().interrupt();
            server.stop();
        }
    }
}
