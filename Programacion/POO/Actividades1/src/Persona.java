public class Persona {
    private String dni;
    private String nombre;
    private String apellido;
    private int edad;

    public Persona(String dni, String nombre, String apellido, int edad) {
        this.dni = dni;
        this.nombre = nombre;
        this.apellido = apellido;
        this.edad = edad;
    }
    private Persona() {

    }

    public String getDni() {
        return dni;
    }
    public void setDni(String dni) {
        this.dni = dni;
    }
    public String getNombre() {
        return nombre;
    }
    public void setNombre(String nombre) {
        this.nombre = nombre;
    }
    public String getApellido() {
        return apellido;
    }
    public void setApellido(String apellido) {
        this.apellido = apellido;
    }
    public int getEdad() {
        return edad;
    }
    public void setEdad(int edad) {
        this.edad = edad;
    }

    public void imprime() {
        System.out.println("Dni: " + dni + " Nombre : " + nombre + " Apellido : " + apellido + " Edad : " + edad);
    }

    public boolean esMayorEdad(int edad) {
        if (this.edad >= 18) {
            System.out.println("mayor de edad");
            return true;
        }else{
            System.out.println("menor de edad");
            return false;
        }
    }

    public boolean esJubilado(int edad) {
        if (this.edad >= 65) {
            System.out.println("jubilado");
            return true;
        } else {
            System.out.println("no jubilado");
            return false;
        }
    }

    public int diferenciaEdad(Persona p){
        int diferencia = Math.abs(this.edad - p.getEdad());
        System.out.println(diferencia);
        return diferencia;
    }

}
