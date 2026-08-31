// Descarga un archivo generado en servidor. El escritorio usaba SaveFileDialog y escribía
// con File.WriteAllText; en la web el navegador es quien guarda.
window.descargarArchivo = (nombre, contenidoBase64, tipo) => {
    const binario = atob(contenidoBase64);
    const bytes = new Uint8Array(binario.length);
    for (let i = 0; i < binario.length; i++) { bytes[i] = binario.charCodeAt(i); }
    const blob = new Blob([bytes], { type: tipo });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = nombre;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    URL.revokeObjectURL(url);
};
