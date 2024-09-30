Algoritmo sin_titulo
	Definir horoscopo Como Caracter
	Escribir "Dime el dia que naciste"
	Leer dia
	Escribir "Dime el mes que naciste"
	Leer mes
	
	Segun mes
		Caso 1:
			Si dia < 20
				horoscopo = "Capricornio"
			SiNo
				horoscopo = "Aquario"
			FinSi
		Caso 2:
			Si dia < 20
				horoscopo = "Aquario"
			SiNo
				horoscopo = "Piscis"
			FinSi
		Caso 3:
			Si dia < 21
				horoscopo = "Piscis"
			SiNo
				horoscopo = "Aries"
			FinSi
		Caso 4:
			Si dia < 20
				horoscopo = "Aries"
			SiNo
				horoscopo = "Tauro"
			FinSi
		Caso 5:
			Si dia < 21
				horoscopo = "Tauro"
			SiNo
				horoscopo = "Géminis"
			FinSi
		Caso 6:
			Si dia < 21
				horoscopo = "Géminis"
			SiNo
				horoscopo = "Cáncer"
			FinSi
		Caso 7:
			Si dia < 23
				horoscopo = "Cáncer"
			SiNo
				horoscopo = "Leo"
			FinSi
		Caso 8:
			Si dia < 23
				horoscopo = "Leo"
			SiNo
				horoscopo = "Virgo"
			FinSi
		Caso 9:
			Si dia < 23
				horoscopo = "Virgo"
			SiNo
				horoscopo = "Libra"
			FinSi
		Caso 10:
			Si dia < 23
				horoscopo = "Libra"
			SiNo
				horoscopo = "Escorpio"
			FinSi
		Caso 11:
			Si dia < 23
				horoscopo = "Escorpio"
			SiNo
				horoscopo = "Sagitario"
			FinSi
		Caso 12:
			Si dia < 22
				horoscopo = "Sagitario"
			SiNo
				horoscopo = "Capricornio"
			FinSi
	FinSegun
	
	Escribir "Tu horoscopo es: ", horoscopo
FinAlgoritmo
