package interfaces;

import models.Usuario;

public interface Prestable {
    boolean prestar(Usuario usuario);
    boolean devolver(Usuario usuario);
}
