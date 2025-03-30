package models;

import java.util.ArrayList;
import java.util.List;

public class Biblioteca {
    //items salia como advertencia y me ponia que esto podria ser final
    //como no la voy a reasignar y tampoco a instanciarla de nuevo, no se va a cambair
    private static final List<ItemsBiblioteca> items = new ArrayList<>();

    //metodos estaticos para la gestion de la biblioteca
    public static void agregarItem(ItemsBiblioteca item) {
        items.add(item);
    }

    public static List<ItemsBiblioteca> getItems() {
        return items;
    }

    //funciona exactamente igual a buscar correo de usuario
    public static ItemsBiblioteca buscarItems(String titulo){
        //recorre todos los items de la biblioteca o sea, los libros, comics y revistas
        for (ItemsBiblioteca item : items) {
            //comprueba si existe alguno igual al que indico el usuario por teclado
            if(item.getTitulo().equalsIgnoreCase(titulo)) {
                //y devuelve ese item
                return item;
            }
        }
        //si no coincide ningun titulo con los items existentes devuelve nulo
        return null;
    }
}
