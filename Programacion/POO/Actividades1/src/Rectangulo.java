public class Rectangulo {
    private int x1, y1, x2, y2;

    public Rectangulo() {

    }
    public Rectangulo(int x1, int y1, int x2, int y2) {
        if (x1 < x2 && y1 < y2) { // Verificación de las coordenadas correctas
            this.x1 = x1;
            this.y1 = y1;
            this.x2 = x2;
            this.y2 = y2;
        } else {
            System.out.println("ERROR al instanciar Rectangulo. Coordenadas no válidas.");
            this.x1 = this.y1 = this.x2 = this.y2 = 0; // Valores predeterminados en caso de error
        }
    }

    public int getX1() {
        return x1;
    }

    public void setX1(int x1) {
        if (x1 < this.x2) {
            this.x1 = x1;
        } else {
            System.out.println("ERROR al establecer x1. Coordenada no válida.");
            this.x1 = this.y1 = 0;
        }
    }

    public int getY1() {
        return y1;
    }

    public void setY1(int y1) {
        if (y1 < this.y2) {
            this.y1 = y1;
        } else {
            System.out.println("ERROR al establecer y1. Coordenada no válida.");
            this.x1 = this.y1 = 0;
        }
    }

    public int getX2() {
        return x2;
    }

    public void setX2(int x2) {
        if (x2 > this.x1) {
            this.x2 = x2;
        } else {
            System.out.println("ERROR al establecer x2. Coordenada no válida.");
            this.x2 = this.y2 = 0;
        }
    }

    public int getY2() {
        return y2;
    }

    public void setY2(int y2) {
        if (y2 > this.y1) {
            this.y2 = y2;
        } else {
            System.out.println("ERROR al establecer y2. Coordenada no válida.");
            this.x2 = this.y2 = 0;
        }
    }

    public void setX1Y1(int x1, int y1) {
        if (x1 < this.x2 && y1 < this.y2) {
            this.x1 = x1;
            this.y1 = y1;
        } else {
            System.out.println("ERROR al establecer x1, y1. Coordenadas no válidas.");
            this.x1 = this.y1 = 0;
        }
    }

    public void setX2Y2(int x2, int y2) {
        if (x2 > this.x1 && y2 > this.y1) {
            this.x2 = x2;
            this.y2 = y2;
        } else {
            System.out.println("ERROR al establecer x2, y2. Coordenadas no válidas.");
            this.x2 = this.y2 = 0;
        }
    }

    public void setAll(int x1, int y1, int x2, int y2) {
        if (x1 < x2 && y1 < y2) {
            this.x1 = x1;
            this.y1 = y1;
            this.x2 = x2;
            this.y2 = y2;
        } else {
            System.out.println("ERROR al establecer todas las coordenadas. Coordenadas no válidas.");
            this.x1 = this.y1 = this.x2 = this.y2 = 0;
        }
    }

    public void imprimir() {
        System.out.println("Rectángulo [(" + x1 + ", " + y1 + "), (" + x2 + ", " + y2 + ")]");
    }

    public int getPerimetro() {
        int ancho = x2 - x1;
        int alto = y2 - y1;
        return 2 * (ancho + alto);
    }

    public int getArea() {
        int ancho = x2 - x1;
        int alto = y2 - y1;
        return ancho * alto;
    }

}
