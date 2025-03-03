import models.Password;

import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.printf("Dime la longitud de la array");
        int longitud = sc.nextInt();
        sc.nextLine();

        Password[] passwords = new Password[longitud];
        boolean[] seguras = new boolean[passwords.length];

        System.out.printf("Dime la longitud de las contras");
        int longitudPasswords = sc.nextInt();
        sc.nextLine();

        for(int i = 0; i < passwords.length; i++){
            passwords[i] = new Password(longitudPasswords);
            seguras[i] = passwords[i].esFuerte();

            for(int j = 0; j < i; j++){
                if(passwords[j].equal(passwords[i])){
                    i--;
                    break;
                }
            }
        }
        for(int i = 0; i < passwords.length; i++){
            System.out.println(passwords[i].getPasswordValue() + "" + seguras[i]);
        }
    }
}