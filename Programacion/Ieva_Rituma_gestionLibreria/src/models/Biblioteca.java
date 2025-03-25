package models;

import java.util.ArrayList;
import java.util.List;

public class Biblioteca {
    private static List<ItemsBiblioteca> items = new ArrayList<>();

    public static void agregarItem(ItemsBiblioteca item) {
        items.add(item);
    }

    public static List<ItemsBiblioteca> getItems() {
        return items;
    }
}
