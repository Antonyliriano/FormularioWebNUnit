document.getElementById('btnEnviar').addEventListener('click', function () {
  let nombre = document.getElementById('nombre').value;
  let correo = document.getElementById('correo').value;
  let clave = document.getElementById('clave').value;
  let genero = document.getElementById('genero').value;
  let terminos = document.getElementById('terminos').checked;

  if (nombre && correo && clave && genero && terminos) {
    document.getElementById('mensaje').textContent = 'Formulario enviado correctamente ✅';
  } else {
    document.getElementById('mensaje').textContent = 'Por favor complete todos los campos ❌';
  }
});
