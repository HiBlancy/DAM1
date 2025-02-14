public class Main {
    public static void main(String[] args) {
        // inicializacion rapida
        String texto = "hola que tal";

        // inicializacion normal de ojeto
        String textoObj = new String("Hola que tal");

        //devuelve la cantidad de caracteres, espacios tambien cuentan
        String texto1 = "hola que tal";
        int longitud = texto1.length();

        // devuelve el caracter de la posicion 1, en este caso o
        char caracter = texto1.charAt(1);

        //compara los textos, tiene en cuento Case Sensitive, mayus y minus
        boolean igual = texto1.equals(textoObj);
        // da falso ya que uno tiene H minus y otro mayus

        // igual que el anterior pero ignora las mayus y minus
        boolean igualNoCase = texto1.equalsIgnoreCase(textoObj);

        // comprueba si tiene cierta palabra o letra exactamente igual al que busco
        boolean contiene = texto1.contains("que");

        //compara los caracteres teniendo en cuenta la tabla ASCII
        // si son iguales, 0
        String compara1 = "aaa"; //si este es mas grande, mayor a 0
        String compara2 = "bbb"; //si este es mas grande, menor a 0
        int comparacion = compara1.compareTo(compara2); // da -1, si el 1r elementos fuera fff, daria 7
        //TEMA DE SI LOS CARACTERES SON DIFERENTES
        //se queda con el 1r valor diferente si es aaa -> ac! = daria -2
        //ignora todoo lo demas
        //lo mismo, pero ignora las mayus y minus
        int comparacionNoCase = compara1.compareToIgnoreCase(compara2);
        // si fuera AAA -> aaa = daria 0.

        //pilla el trozo del texto que indique excepto el ultimo valor
        //rangos -> los iniciales son inclusivos, los pilla. en cambio los finales son exclusivos, los ignora
        String cadena = "Hola que tal como estas";
        String trozo = cadena.substring(0 , 7); // sacaria -> Hola qu
        String trozo2 = cadena.substring(6 , cadena.length()); // desde u hasta el final
        String trozo3 = cadena.substring(8); // desde el espacio hasta el final

    }
}