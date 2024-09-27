Algoritmo suma_numeros
	Definir nombre Como Caracter
	nombre = "a"
	
	pedirNombre(nombre)
FinAlgoritmo

Funcion pedirNombre(nombre)
	Escribir "Nombre del alumno"
	Leer nombre
	
	Si nombre <> ""
		CalcularNotas(nombre)
	FinSi
FinFuncion

Funcion CalcularNotas(nombre)
	Definir notaFinal, notaPractica, notaProblemas, notaTeorico Como Real
	
		Escribir "Nota de la practica"
		Leer notaPractica
		Si notaPractica >= 0 y notaPractica <= 10 //si es nulo debe dar error tambien?
			notaPractica = notaPractica
		Sino 
			Escribir "Error"
			pedirNombre(nombre)
		FinSi
		
		Escribir "Nota del problema"
		Leer notaProblemas
		Si notaProblemas >= 0 y notaProblemas <= 10 
			notaProblemas = notaProblemas
		Sino 
			Escribir "Error"
			pedirNombre(nombre)
		FinSi
		
		Escribir "Nota de la teorica"
		Leer notaTeorico
		Si notaTeorico >= 0 y notaTeorico <= 10 
			notaTeorico = notaTeorico
			notaFinal = (notaPractica * 0.1) + (notaProblemas * 0.5) + (notaTeorico * 0.4)
			Escribir nombre , " tiene nota final de: ", notaFinal
		Sino 
			Escribir "Error"
			pedirNombre(nombre)
		FinSi
		
		pedirNombre(nombre)
FinFuncion
	