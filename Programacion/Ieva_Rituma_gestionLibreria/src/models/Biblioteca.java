package models;

import java.util.ArrayList;

public class Biblioteca {
    //lista de itemsBiblioteca, que los items son los que heredan de esa clase
    private static ArrayList<ItemsBiblioteca> items = new ArrayList<>();

    //metodos estaticos para la gestion de la biblioteca

    //agrega el item, desde main con el metodo de agregarItem
    //recibe cualquier posible item que hereda de ItemsBiblioteca y lo añade a una lista
    public static void agregarItem(ItemsBiblioteca item) {
        items.add(item);
    }

    public static ArrayList<ItemsBiblioteca> getItems() {
        return items;
    }

    //se muestan todos los items que hay en la lista por pantalla
    public static  void  mostrarItems() {
        //los recorre todos los items existentes y los muestra en pantalla
        for (ItemsBiblioteca item : items) {
            System.out.println(item);
        }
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
