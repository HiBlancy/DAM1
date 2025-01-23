import java.util.*;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        ArrayList<String> palabras = new ArrayList<>();

        for(int i = 0; i < 10; i++){
            System.out.println("Dame una palabra");
            palabras.add(sc.nextLine());
        }

        Collections.sort(palabras);

        System.out.println("Palabras ordenadas" + palabras);
    }
}