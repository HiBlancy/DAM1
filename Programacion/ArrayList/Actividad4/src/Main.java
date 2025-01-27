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

        //ordenar por palo
        for(int i = 0; i < baraja.size(); i++){
            for(int j = 1; j < baraja.size() - i; j++){
                if((baraja.get(j + 1).getPalo().compareTo(baraja.get(j).getPalo()) < 0)
                        && (baraja.get(j + 1).getNumero() < baraja.get(j).getNumero())){
                    Carta aux = baraja.get(j);
                    baraja.set(j, baraja.get(j + 1));
                    baraja.set(j + 1 , aux);
                }

            }
        }

        for (Carta c: baraja){
            System.out.println(c);
        }
    }
}