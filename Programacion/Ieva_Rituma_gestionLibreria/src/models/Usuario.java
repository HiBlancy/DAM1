package models;

import java.util.ArrayList;
import java.util.List;

public class Usuario {
    private String nombre;
    private String email;
    private List<ItemsBiblioteca> prestados;

    public Usuario() {
        this.prestados = new ArrayList<>();
    }

    public Usuario(String nombre, String email, List<ItemsBiblioteca> prestados) {
        this.nombre = nombre;
        this.email = email;
        this.prestados = prestados;
    }

    public String getNombre() {
        return nombre;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public List<ItemsBiblioteca> getPrestados() {
        return prestados;
    }

    public void setPrestados(List<ItemsBiblioteca> prestados) {
        this.prestados = prestados;
    }
}
