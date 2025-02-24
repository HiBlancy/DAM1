package paquete2;

public class Restas {
    public static void ejecutar(){
        int r = restar2Nums(2, 3);
        int r2 = restar3Nums(2, 4, 6);
    }

    //se puede acceder desde cualquier lado
    public static int restar2Nums(int a, int b){
        return a - b;
    }

    //solo se accede de la misma clase
    private static int restar3Nums(int a, int b, int c){
        return a - b - c;
    }

    //si no tiene modificador solo pueden acceder los del mismo paquete
    //o sea, las divisiones pueden llegar a esta funcion
    static int restar4Nums(int a, int b, int c, int d){
        return a - b - c - d;
    }
}
