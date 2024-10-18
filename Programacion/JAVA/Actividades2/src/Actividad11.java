import java.util.Scanner;

public class Actividad11 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        int intento = 1;
        int claveIntento = 9875;
        int clave = 1234;

        while(intento <= 4 && clave != claveIntento){
            intento ++;
            System.out.println("Dame la clave");
            claveIntento = sc.nextInt();
            sc.nextLine();
        }
        if(claveIntento == clave)
        {
            System.out.println("La caja fuerte se ha abierto satisfactoriamente");
        }
        else{
            System.out.println("Lo siento, esa no es la combinación");
        }
    }
}
