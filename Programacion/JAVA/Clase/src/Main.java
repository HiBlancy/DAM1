import java.util.InputMismatchException;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {

        try{ //Sabemos que algo puede petar, por eso lo metemos dentro del try
            Scanner sc = new Scanner(System.in);
            System.out.println("Dame un num");
            int numero = sc.nextInt();

             int division = 10 / numero;
//        } catch (InputMismatchException e){ //
//            e.printStackTrace();
//        } catch (ArithmeticException e){
//            e.printStackTrace();
        } catch (Exception e){ //utilizar la generica sirve para ver que error es
            e.printStackTrace();
        } finally { //lo hace si o si, es como si escribes codigo debajo

        }
        System.out.println("Hola");
    }
}