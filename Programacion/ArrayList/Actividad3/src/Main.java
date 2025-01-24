import Models.Carta;
import java.util.ArrayList;

public class Main {
    public static void main(String[] args) {
        ArrayList<Carta> baraja = new ArrayList<>();

        for (int i = 0; i < 10; i ++){
            //Generar un objeto de tipo carta aleatoriamente, usando constructor vacio
            Carta carta = new Carta();

            //recorer la vista de cartas compobando si hay repetida
            boolean existe = false;
            for(int j = 0; j < baraja.size(); j++){
                //comparamos el nombre de la carta de la iteracion actual con el nombre
                // de la carta que acabamos de generar
                if(baraja.get(j).getNombre().equals(carta.getNombre())){
                    existe = true;
                }
            }
            //cuando ya se ha comparado la carta generada con toda la lista
            if(existe){
                //si existe, se le resta el contador al bucle principal para volver a generar
                i--;
            }else {
                //si no existe anadimos la carta generada al ArrayList
                baraja.add(carta);
            }
        }

        for (Carta c: baraja){
            System.out.println(c);
        }
    }
}