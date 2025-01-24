import Models.Carta;
import java.util.ArrayList;

public class Main {
    public static void main(String[] args) {
        ArrayList<Carta> baraja = new ArrayList<>();

        for (int i = 0; i < 10; i ++){
            Carta carta = new Carta();

            boolean existe = false;
            for(int j = 0; j < baraja.size(); j++){
                if(baraja.get(j).getNombre().equals(carta.getNombre())){
                    existe = true;
                }
            }
            if(existe){
                i--;
            }else {
                baraja.add(carta);
            }
        }

        for(int i = 0; i < baraja.size(); i++){
            for(int j = 1; j < baraja.size() - 1; j++){
                if(baraja.get(j + 1).getNombre() < baraja.get(j)){

                }

            }
        }

        for (Carta c: baraja){
            System.out.println(c);
        }
    }
}