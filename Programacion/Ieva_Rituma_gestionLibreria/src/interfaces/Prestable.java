package interfaces;

import models.Usuario;

public interface Prestable {
    boolean prestar(Usuario usuario);
    boolean devolver(Usuario usuario);

    //Interfaz -> lista de acciones que una clase al implementarlo debe seguir
    //se deben implemenat sus metodos o dara error
    //se pueden implmentar varias interfaces
}
