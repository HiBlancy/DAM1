package models;

import java.util.ArrayList;
import java.util.List;

public class Usuario {
    private String nombre;
    private String email;
    private List<ItemsBiblioteca> prestados;

    //clase usuario con sus datos y una lista de los items prestados de la bibliotecta

    //contructor vacio y con parametros
    public Usuario() {
        this.prestados = new ArrayList<>();
    }
    //aseguramos que la lista siempre este inicializada cuando se cree un objeto usuaario
    public Usuario(String nombre, String email, List<ItemsBiblioteca> prestados) {
        this.nombre = nombre;
        this.email = email;
        this.prestados = prestados;
    }

    //contructor solo con el nombre y email para cuando anadimos uno nuevo
    public Usuario(String nombre, String email) {
        this.nombre = nombre;
        this.email = email;
    }

    //getters y setters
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

    //metodo para buscar a un usuario con su email
    public static Usuario buscarPorCorreo(ArrayList<Usuario> usuarios, String email) {
        //recorre todos los usuarios existentes en la arraylist
        for (Usuario usuario : usuarios) {
            //comprueba si existe un usuario con el email dado por consola
            //.equalsIgnoreCase -> para ignorar mayus y minus para buscar el email del usuario
            if (usuario.getEmail().equalsIgnoreCase(email)) {
                //devuelve el usuario al cual le correponde ese email
                return usuario;
            }
        }
        //si no hay usuario con ese email devuelve nulo
        return null;
    }

    @Override
    public String toString() {
        return "Nombre del usuario: " + nombre +
                " email del usuario: " + email +
                ", prestados: " + prestados;
    }
}
