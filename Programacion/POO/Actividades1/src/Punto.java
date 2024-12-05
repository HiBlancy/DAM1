public class Punto {
    //atrbutos
    private int x;
    private int y;

    //Contructores
    public Punto(int x, int y) {
        this.x = x;
        this.y = y;
    }
    public Punto() {
    }

    //Getters y setters
    public int getX() {
        return this.x;
    }
    public void setX(int x) {
        this.x = x;
    }
    public int getY() {
        return this.y;
    }
    public void setY(int y) {
        this.y = y;
    }

    //Metodods
    public void imprime(){
        System.out.println("X: " + this.x + " Y: " + this.y);
    }
    public void setXY(int x, int y) {
        this.x = x;
        this.y = y;
    }

    public void desplaza (int dx, int dy) {
        this.x += dx;
        this.y += dy;
    }

    public double distancia(Punto p){
        // p1.distancia(p2);
        // this -> objeto desde el cual se llama al metodo -> p1
        // p -> objeto que se pasa por parametro -> p2
        // y ambos usan x para pillar ese valor
        System.out.println("this X: " + this.x + " p x: " + p.getX());
        double distania = Math.sqrt(Math.pow(p.getX() - this.x, 2) + Math.pow(p.getY() - this.y, 2));
        return distania;
    }
}
