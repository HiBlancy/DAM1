import java.util.Scanner;

public class Ejemplo {
    public static void main(String[] args) {
        try{
            Scanner sc = new Scanner(System.in);
            System.out.println("dime tu edad");
            int edad = sc.nextInt();

            if (edad < 0)
            {
                throw new Exception("la edad no puede ser negativo");
            }
        }catch (Exception e){
            System.out.println(e.getMessage());
        }
    }
}
