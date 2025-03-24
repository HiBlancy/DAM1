import models.Serie;
import models.Videojuego;

import java.util.ArrayList;

public class Main {
    public static void main(String[] args) {
        ArrayList<Serie> series = new ArrayList<>();
        ArrayList<Videojuego> videojuegos = new ArrayList<>();

        videojuegos.add(new Videojuego());
        videojuegos.add(new Videojuego());
        videojuegos.add(new Videojuego());

        series.add(new Serie());
        series.add(new Serie());
        series.add(new Serie());

        //entregamos algunos videjuegos y series, esto cambia su valor entregado
        videojuegos.get(1).entregar();

        series.get(0).entregar();
        series.get(2).entregar();

        int contVJEntregados = 0;
        for(Videojuego v: videojuegos){
            if(v.isEntregado()){
                contVJEntregados++;
            }
        }
        System.out.println("Hay " + contVJEntregados + " juegos entregados");

        int contSerEntregados = 0;
        for(Serie s: series){
            if(s.isEntregado()) {
                contSerEntregados++;
            }
        }
        System.out.println("Hay " + contSerEntregados + " juegos entregados");

        //Comprobar cual tiene mas horas estimadas
        Videojuego videoMasHoras = new Videojuego();
        for(Videojuego v: videojuegos){
            //comareTo devuelve la diferencia de horas, si el objeto desde el cual llama al metodo
            // tiene mas horas, el metodo devolvera un num mayor a 0
            if (v.compareTo(videoMasHoras) > 0){
                //si tiene mas horas, sobreescribimos el objeto de aux que es el que almacena el
                // videjuego con mas horas
                videoMasHoras = v;
            }
        }
        System.out.println("El videjuego con mas horas es " + videoMasHoras);

        //Serie con mas temporadas
        Serie serieMasTemporadas = new Serie();
        for(Serie s: series) {
           if (s.compareTo(serieMasTemporadas) > 0){
               serieMasTemporadas = s;
           }
        }
        System.out.println("La serie con mas temporadas es " + serieMasTemporadas);
    }
}