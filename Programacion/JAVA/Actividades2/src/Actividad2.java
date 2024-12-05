import java.util.Scanner;

public class Actividad2 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime la hora");
        int hora = sc.nextInt();
        sc.nextLine(); //se limpia el buffer ya que es INT

        if (hora >= 6 && hora <= 12) {
            System.out.println("Buenos dias");
        }
        else if (hora >= 13 && hora <= 20) {
            System.out.println("Buenas tardes");
        }
        else if (hora >= 21 && hora < 24 || hora >= 0 && hora <= 5){
            System.out.println("Buenas noches");
        }
        else {
            System.out.println("Hora incorrecta");
        }

    }
}
