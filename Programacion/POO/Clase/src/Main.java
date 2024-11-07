import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        Perro perrete = new Perro("Husky" , "blanco", 3);
        Perro perrete2 = new Perro("Golden", "negro", 7);

        perrete2.sentarse();

        System.out.println("dime la raza de tu perro");
        String raza = sc.nextLine();
        System.out.println("dime el color de tu perro");
        String color = sc.nextLine();
        System.out.println("dime la edde tu perro");
        int edad = sc.nextInt();
        sc.nextLine();

        Perro perroUser = new Perro(raza, color, edad);
    }
}