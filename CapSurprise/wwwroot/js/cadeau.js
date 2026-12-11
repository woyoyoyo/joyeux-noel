// Bibliothèques chargées à la demande, seulement au moment de fabriquer le PDF.
const LIBS = [
    "https://cdnjs.cloudflare.com/ajax/libs/html2canvas/1.4.1/html2canvas.min.js",
    "https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js",
];

function chargerScript(src) {
    return new Promise((ok, ko) => {
        if (document.querySelector(`script[src="${src}"]`)) return ok();
        const s = document.createElement("script");
        s.src = src;
        s.onload = ok;
        s.onerror = () => ko(new Error("Chargement impossible : " + src));
        document.head.appendChild(s);
    });
}

function telecharger(fichier) {
    const url = URL.createObjectURL(fichier);
    const a = document.createElement("a");
    a.href = url;
    a.download = fichier.name;
    document.body.appendChild(a);
    a.click();
    a.remove();
    setTimeout(() => URL.revokeObjectURL(url), 10000);
}

window.cadeau = {
    _fichier: null,

    // Photographie le billet (élément caché, sans animation) et en fait un PDF à sa taille.
    preparer: async (idElement, nomFichier) => {
        for (const src of LIBS) await chargerScript(src);
        const el = document.getElementById(idElement);
        const canvas = await window.html2canvas(el, { scale: 2.5, backgroundColor: "#ffffff" });
        const largeur = 90; // mm
        const hauteur = largeur * canvas.height / canvas.width;
        const pdf = new window.jspdf.jsPDF({ unit: "mm", format: [largeur, hauteur], orientation: hauteur > largeur ? "portrait" : "landscape" });
        // JPEG : quelques centaines de Ko au lieu de ~10 Mo en PNG.
        pdf.addImage(canvas.toDataURL("image/jpeg", 0.9), "JPEG", 0, 0, largeur, hauteur);
        window.cadeau._fichier = new File([pdf.output("blob")], nomFichier, { type: "application/pdf" });
    },

    // Ouvre le menu de partage du téléphone (WhatsApp…) avec le PDF.
    // Renvoie "ok", "annule", "refuse" (il faut un nouveau toucher) ou "telecharge" (ordinateur).
    envoyer: async (texte) => {
        const fichier = window.cadeau._fichier;
        if (!fichier) return "refuse";
        if (navigator.canShare && navigator.canShare({ files: [fichier] })) {
            try {
                await navigator.share({ files: [fichier], text: texte });
                return "ok";
            } catch (e) {
                if (e.name === "AbortError") return "annule";
                if (e.name === "NotAllowedError") return "refuse";
                throw e;
            }
        }
        telecharger(fichier);
        return "telecharge";
    },

    defiler: (id) => {
        const el = document.getElementById(id);
        if (el) el.scrollIntoView({ behavior: "smooth", block: "start" });
    },

    haut: () => window.scrollTo({ top: 0, behavior: "smooth" })
};
