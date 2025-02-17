import java.util.Arrays;
import java.util.Locale;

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

        //transform a una cadena de texto el dato primitivo que le pasemos como parametro
        //metodo statico, se tiene que llamar desde la clase String
        int numero =  56;
        //String conversion = numero = " ";
        //conversion = String.valueOf(numero);

        //cambia el primer valor por el segundo
        String cadena2 = "Hola que tal como estas";
        String reemplazo = cadena2.replaceAll(" ", "_");

        //devuelve la posicion de donde se encuentra, siempre el primer caracter
        int posicion = cadena2.indexOf("tal");
        //busca a partir de la poscion 10
        // si se le pone el posicion en vez de 10, hay que poner +1, si no va a contar el mismo
        int posicion2 = cadena2.indexOf("ta", 10);

        //comprueba si la cadena empieza / termina por lo introduzido
        boolean empieza = cadena2.startsWith("Hola");
        boolean termina = cadena.endsWith("estas");

        //pasar la cadena de texto a mayus o minus entera
        // esto puede servir mucho a la hora de comprar textos
        String cadena3 = "HOLA qUE tal";
        String minus = cadena3.toLowerCase();
        String mayus = cadena3.toUpperCase();

        //pilla la frase y la separa por lo indicado, este caso espacios, y genera un array de strings
        String[] palabras = cadena2.split(" ");
        System.out.printf(Arrays.toString(palabras));

        //devuelve los caracteres de la cadena, separados por comas
        char[] caracteres = cadena2.toCharArray();
        System.out.printf(Arrays.toString(caracteres));

        //CONVERTIR DE TIPO CADENA A TIPO PRIMITVO
        //necesario usar el metodo parse y a que se quiere convertir
        //convertir de string y int
        String numeroText = "56";
        int entero = Integer.parseInt(numeroText);
        String boolText = "true";
        Boolean boleano = Boolean.parseBoolean(boolText);
        //int -> Integer / long -> Long / float -> Float / double -> Double / byte -> Byte / short -> Short
    }
}