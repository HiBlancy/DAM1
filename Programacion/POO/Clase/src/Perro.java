public class Perro {
    //Atributos
    //Constructores
    //getters y setters

    private String raza;
    private String color;
    private int edad;

    //2 construcotres, 1 vacio y otro con todoo
    public Perro() {

    }
    public Perro(String raza, String color, int edad) {
        this.raza = raza;
        this.color = color;
        this.edad = edad;
    }

    public String getRaza() {
        return this.raza;
    }

    public void setRaza(String raza) {

    }
    public String getColor() {
        return this.color;
    }
    public void setColor(String color) {

    }
    public int getEdad() {
        return this.edad;
    }
    public void setEdad(int edad) {

    }

    public void sentarse(){
        System.out.println("Perro " + this.raza + " sentado");
    }
}
