import java.io.File;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        String cadenaRuta = "";

        do{
            System.out.print("dime ruta o vacio para salir");
            cadenaRuta = sc.nextLine();

            if (!cadenaRuta.isEmpty()) {
                File ruta = new File(cadenaRuta);
                muestraInfoRuta(ruta);
            }
        }while (!cadenaRuta.isEmpty());
    }

    public static void muestraInfoRuta(File f){
        if (!f.exists()) {
            System.out.println("ruta no existe");
        }else {
            if (f.isFile()) {
                System.out.println(f.getName());
            } else {
                File[] archivos = f.listFiles();
                for (File archivo : archivos) {
                    if (archivo.isDirectory()) {
                        System.out.println("[*] " + archivo.getName());
                    } else {
                        System.out.println("[A] " + archivo.getName());
                    }
                }
            }
        }
    }
}