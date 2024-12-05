Algoritmo sin_titulo	
	LeerOperacion(operacion)
FinAlgoritmo

Funcion LeerOperacion(operacion)
	Escribir "1 para Suma"
	Escribir "2 para Resta"
	Escribir "3 para Producto"
	Escribir "4 para Division"
	Escribir "5 para Salir"
	Escribir "Que quieres hacer?"
	Leer operacion
	
	FuncionCorrecta(operacion)
FinFuncion

Funcion FuncionCorrecta(operacion)
	Si operacion = 5
		Escribir  "Adios"			
	SiNo
		Si operacion < 5 y operacion > 0
			Calcular(operacion)
		SiNo
			Limpiar Pantalla
			Escribir "Opcion incorrecta"
			LeerOperacion(operacion)
		FinSi
	FinSi
FinFuncion

Funcion Calcular(operacion)
	Definir resultado, num1, num2 Como Real
	
	Escribir "Primer numero"
	Leer num1
	Escribir "Segundo numero"
	Leer num2
	
	Segun operacion
		Caso 1:
			CalucloFinal(num1 + num2)
		Caso 2:
			CalucloFinal(num1 - num2)
		Caso 3:
			CalucloFinal(num1 % num2)
		Caso 4:
			Si num2 > 0 Y num2 <= 4
				CalucloFinal(num1 / num2)
			SiNo
				Divison(num1, num2)				
			FinSi
	FinSegun
FinFuncion

Funcion Divison(num1, num2)
	Escribir "Opcion no valida"
	Escribir "Dame otro denominador"	
	Leer num2
	
	Si num2 > 0 Y num2 <= 4
		CalucloFinal(num1 / num2)
	SiNo
		Divison(num1, num2)				
	FinSi
FinFuncion

Funcion CalucloFinal(resultado)
	Escribir "El resultado es: ", resultado
FinFuncion
	