import models.Coche;
import models.Moto;
import models.Vehiculo;
import models2.Animal;
import models2.Gato;
import models2.Perro;

import java.util.ArrayList;

public class Main {
    public static void main(String[] args) {
//        Vehiculo vehiculo1 = new Vehiculo();
//        vehiculo1.setMarca("Ford");
//        vehiculo1.getMatricula();
//        vehiculo1.arrancar();
//
//        Coche coche1 =new Coche();
//        coche1.setNumPuertas(2);
//        coche1.setMatricula("fuwef");
//        coche1.getMarca();
//        coche1.arrancar();
//
//        Moto moto1 = new Moto();
//        moto1.setCilindrada(100);
//        moto1.getMatricula();
//        moto1.arrancar();

        Animal animal1 = new Animal("Rex", 4);
        animal1.getNombre();
        animal1.hablar();

        Perro perro1 = new Perro("rex", 6, "Pastor Aleman");
        perro1.getRaza();
        perro1.getNombre();
        perro1.hablar();

        Perro perro2 = new Perro("rec", 1, "Husky");

        System.out.println(perro1.equals(perro2));

        Gato gato1 = new Gato();
        gato1.getColor();
        gato1.getNombre();
        gato1.hablar();

        /*POLIMORFISMO*/
        Animal a = new Animal();
        Perro p = new Perro();

        /*UpCasting*/
        Animal animalPerro = new Perro();
        Animal animalGato = new Gato();

        //animalPerro.getRaza();
        animalPerro.hablar();

        /*DownCasting*/
        Perro perroAnimal = (Perro) animalPerro;
        perroAnimal.getRaza();

        ArrayList<Animal> animals = new ArrayList<>();

        animals.add(new Perro());
        animals.add(new Perro());
        animals.add(new Gato());
        animals.add(new Gato());

        for(Animal animal : animals) {
            animal.hablar();

            if(animal instanceof Perro) {
                Perro perro = (Perro) animal;
                perro.getRaza();
                System.out.println("Es un perro");
            }else if(animal instanceof Gato) {
                Gato gato = (Gato) animal;
                gato.getColor();
                System.out.println("Es un gato");
            }else {
                System.out.println("Es un animal");
            }
        }
    }
}