# Notas sobre la revision

Los comentarios sobre los hallazgos o errores identificados se encuentran dentro del archivo `ShipmentProcessor.cs`.

Como mejora, se observa que las pruebas unitarias en ShipmentStateMachineTests actualmente solo tienen en cuenta resultados positivos. Se aconseja agregar tambien pruebas para caminos de fallo, validando escenarios negativos, errores esperados y comportamientos no exitosos.
