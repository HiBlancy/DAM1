import java.io.File;

public class Main {
    public static void main(String[] args) {
        //eliminar carpeta fotos
        File carpetaFotos = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos/MisCosas/Fotografias");
        boolean fotosEliminada = borrarTodo(carpetaFotos);
        if (fotosEliminada){
            System.out.println("se ha eliminado la carpeta fotos");
        }else{
            System.out.println("no se ha podido eliminar la carpeta");
        }

        //eliminar carpeta libros
        File carpetaLibros = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos/MisCosas/Libros");
        if (borrarTodo(carpetaFotos)){
            System.out.println("se ha eliminado la carpeta libros");
        }else{
            System.out.println("no se ha podido eliminar la carpeta");
        }

        //eliminar carpeta documentos
        File carpetaDocumentos = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos");
        if (borrarTodo(carpetaDocumentos)){
            System.out.println("se ha eliminado la carpeta docuemntos");
        }else{
            System.out.println("no se ha podido eliminar la carpeta");
        }
    }

    private static boolean borrarTodo(File f){
        if(!f.exists()){//si la ruta no existe
            System.out.println("Ruta incorrecta");
            return false;
        }else if(f.isFile()){ //si existe y es un archivo
            return f.delete();
        }else{ //si existe y no es un fichero, asumimos que es un direcorio
            //cogemos todos los elementos conteidos en la carpeta
            File[] conrenidoCarpeta = f.listFiles();

            for(File elemento: conrenidoCarpeta){
                elemento.delete();
            }
            return f.delete();
        }
    }
}