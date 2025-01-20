import java.util.ArrayList;

public class Main {
    public static void main(String[] args) {
        //Al crear tiene 0 elementos, y se van agregan a medidas a medida que se usa
        // lo mismo para eliminar, se elimina la caja y no tiene espacios en blanco

        //Arraylist<tipo de datos> nombre de la array list
        ArrayList<String> nombres;

        //Para inicializarla
        nombres = new ArrayList<>();

        //Para declararla e inicializarla -> no pueden ser de tipos primitivos, deben ser clases Wrapped
        // int -> Integer
        // char -> Character
        // double -> Double
        ArrayList<Integer> numeros = new ArrayList<>();

        //Añadir un elemento al final de ArrayList
        nombres.add("Carlos");
        nombres.add("David");
        nombres.add("Jose");

        //Añadir elemento en una posicion especifica
        nombres.add(1, "Adrian"); //Carlos, Adridan, David, Jose

        //Eliminar elementos
        String elementoEliminado = nombres.remove(1); //o por indice
        boolean borrado = nombres.remove("Marcos"); //o que coincida con el valor determiando

        System.out.println(elementoEliminado);
        System.out.println(borrado);

        //Obtener elemento en posicion x
        System.out.println(nombres.get(0));

        //Modificar elemento
        nombres.set(0, "Alberto");

        //buscar elemento, si da -1 ese elemento no existe
        int posicion = nombres.indexOf("Juan");
        System.out.println(posicion);

        //lastIndexOf devuelve la posicion del ultimo elemento que coincida
        //Tener en cuenta con las busquedas opr objetos(idexOf, remove...) es que
        //por defecto no funcionan con mmodelos de datos (objetos/clases propios

        //Recorrer ArrayList
        //No tienen la propiedad lenght, se usa .size
        for(int i = 0; i < nombres.size(); i++){
            System.out.println(nombres.get(i));
        }

        //leer cada dato
        for(String n: nombres){
            System.out.println(n);
        }
    }
}