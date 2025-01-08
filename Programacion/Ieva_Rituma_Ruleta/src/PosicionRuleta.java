public class PosicionRuleta {
    //atributos de la clase
    private int numero;
    private String color;

    //constructor con los atributos
    public PosicionRuleta(int numero, String color) {
        this.numero = numero;
        this.color = color;
    }

    // constructor vacio
    public PosicionRuleta() {

    }

    // sus getters y setters
    public String getColor() {
        return color;
    }

    public void setColor(String color) {
        this.color = color;
    }

    public int getNumero() {
        return numero;
    }

    public void setNumero(int numero) {
        this.numero = numero;
    }
}
