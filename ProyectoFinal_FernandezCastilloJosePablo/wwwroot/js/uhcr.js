// Solicitudes asíncronas (AJAX) del sistema de matrícula UHCR
(function () {
    function token() {
        var campo = document.querySelector('input[name="__RequestVerificationToken"]');
        return campo ? campo.value : '';
    }

    function mostrarMensaje(texto, ok) {
        var caja = document.getElementById('mensajeAjax');
        if (!caja) return;
        caja.className = 'alert ' + (ok ? 'alert-success' : 'alert-danger');
        caja.textContent = (ok ? '✔ ' : '⚠ ') + texto;
    }

    async function enviar(url) {
        var respuesta = await fetch(url, {
            method: 'POST',
            headers: { 'RequestVerificationToken': token(), 'X-Requested-With': 'XMLHttpRequest' }
        });
        return await respuesta.json();
    }

    // Catálogo: recarga solo la tabla de cursos según el texto y los créditos
    async function cargarTabla() {
        var contenedor = document.getElementById('tablaCursos');
        if (!contenedor) return;
        var buscar = document.getElementById('buscar').value;
        var creditos = document.getElementById('creditos').value;
        var url = '/Catalogo/Tabla?buscar=' + encodeURIComponent(buscar) + '&creditos=' + encodeURIComponent(creditos);
        var respuesta = await fetch(url);
        contenedor.innerHTML = await respuesta.text();
    }

    var temporizador;
    ['buscar', 'creditos'].forEach(function (id) {
        var elemento = document.getElementById(id);
        if (!elemento) return;
        elemento.addEventListener(id === 'buscar' ? 'input' : 'change', function () {
            clearTimeout(temporizador);
            temporizador = setTimeout(cargarTabla, 300);
        });
    });

    document.addEventListener('click', async function (e) {
        // Matricular o retirar un curso
        var botonCurso = e.target.closest('[data-accion]');
        if (botonCurso) {
            botonCurso.disabled = true;
            try {
                var d = await enviar('/Matricula/' + botonCurso.dataset.accion + '?cursoId=' + botonCurso.dataset.curso);
                mostrarMensaje(d.mensaje, d.ok);
                if (d.ok) {
                    if (document.getElementById('tablaCursos')) await cargarTabla();
                    var fila = document.getElementById('fila-' + botonCurso.dataset.curso);
                    if (fila) fila.remove();
                    var total = document.getElementById('totalCreditos');
                    if (total && d.totalCreditos !== undefined) total.textContent = d.totalCreditos;
                } else {
                    botonCurso.disabled = false;
                }
            } catch (error) {
                mostrarMensaje('No se pudo completar la operación. Intente de nuevo.', false);
                botonCurso.disabled = false;
            }
            return;
        }

        // Abrir o cerrar la matrícula de un período
        var botonPeriodo = e.target.closest('[data-periodo]');
        if (botonPeriodo) {
            try {
                var r = await enviar('/Periodos/Alternar?id=' + botonPeriodo.dataset.periodo);
                mostrarMensaje(r.mensaje, r.ok);
                if (r.ok) {
                    document.querySelectorAll('[data-periodo]').forEach(function (b) {
                        var insignia = b.closest('tr').querySelector('.estado-periodo');
                        b.textContent = 'Abrir';
                        insignia.textContent = 'Cerrada';
                        insignia.className = 'badge estado-periodo bg-secondary';
                    });
                    if (r.abierto) {
                        var ins = botonPeriodo.closest('tr').querySelector('.estado-periodo');
                        botonPeriodo.textContent = 'Cerrar';
                        ins.textContent = 'Abierta';
                        ins.className = 'badge estado-periodo badge-ok';
                    }
                }
            } catch (error) {
                mostrarMensaje('No se pudo completar la operación. Intente de nuevo.', false);
            }
            return;
        }

        // Guardar la nota de un estudiante matriculado
        var botonNota = e.target.closest('[data-matricula]');
        if (botonNota) {
            var id = botonNota.dataset.matricula;
            var valor = document.getElementById('nota-' + id).value;
            if (valor === '') {
                mostrarMensaje('Ingrese una nota antes de guardar.', false);
                return;
            }
            try {
                var g = await enviar('/Matriculados/GuardarNota?matriculaId=' + id + '&valor=' + encodeURIComponent(valor));
                mostrarMensaje(g.mensaje, g.ok);
            } catch (error) {
                mostrarMensaje('No se pudo guardar la nota. Intente de nuevo.', false);
            }
        }
    });
})();
