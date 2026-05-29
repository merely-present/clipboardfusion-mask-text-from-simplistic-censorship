const fs = require('fs');
const path = require('path');

function stripComments(jsonc) {
    return jsonc.replace(/\/\/.*$/gm, '');
}

const homoglyphsContent = fs.readFileSync(path.join(__dirname, '../references/homoglyphs.jsonc'), 'utf8');
const homoglyphs = JSON.parse(stripComments(homoglyphsContent));

let dictEntries = [];
for (const key in homoglyphs) {
    const replacements = homoglyphs[key];
    if (replacements && replacements.length > 0) {
        // Escaping key and value for C# string literal
        const keyEscaped = key.replace(/\\/g, '\\\\').replace(/"/g, '\\"');
        const valueEscaped = replacements[0].replace(/\\/g, '\\\\').replace(/"/g, '\\"');
        dictEntries.push(`${' '.repeat(8)}{ "${keyEscaped}", "${valueEscaped}" }`);
    }
}

const templatePath = path.join(__dirname, '../src/main.template.cs');
const csTemplate = fs.readFileSync(templatePath, 'utf8');
const finalCode = csTemplate.replace('/* __HOMOGLYPH_REPLACEMENTS__ */', dictEntries.join(',\n'));

fs.writeFileSync(path.join(__dirname, '../output/main.cs'), finalCode);
console.log('output/main.cs generated successfully.');
