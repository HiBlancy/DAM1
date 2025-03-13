package models2;

public class Perro extends Animal {
    private String raza;

    public Perro() {
        //super();
    }

    public Perro(String nombre, int edad, String raza) {
        // Animal a = new Animal (nombre, edad);
        super(nombre, edad);
        this.raza = raza;
    }

    public Perro(String raza) {
        this.raza = raza;
    }

    public String getRaza() {
        return raza;
    }

    public void setRaza(String raza) {
        this.raza = raza;
    }

    @Override
    public void hablar() {
        System.out.printf("El perro esta ladrano");
    }

    public void setAll(String nombre, int edad, String raza){
        this.raza = raza;
        //super.setNombre(nombre);
        super.nombre = nombre;
        super.edad = edad;
    }

    @Override
    public boolean equals(Object obj) {
        Perro p = (Perro) obj;
        if(this.nombre.equals(p.getNombre())){
            return true;
        }else{
            return false;
        }
    }
}
