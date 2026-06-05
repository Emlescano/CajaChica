<script>
    function validarFecha()
    {
        const valor = document.getElementById("fecha").value
        const partes = valor.split("/")
        const dia = parseInt(partes[0], 10)
        const mes = parseInt(partes[1], 10) - 1
        const anio = parseInt(partes[2], 10)
        const fecha = new Date(anio, mes, dia)
        if (fecha && fecha.getDate() === dia && fecha.getMonth() === mes && fecha.getFullYear() === anio)
        {
            alert("Fecha válida")
        }
        else
        {
            alert("Fecha inválida")
        }
    }
</script>