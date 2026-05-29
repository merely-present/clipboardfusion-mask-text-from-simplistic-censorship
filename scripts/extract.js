const fs = require('fs');

const html = fs.readFileSync('../references/homoglyphs-sample.html', 'utf8');
const trRegex = /<tr>\s*<td>(.*?)<\/td>\s*<td>(.*?)<\/td>\s*<\/tr>/g;
let match;
const result = {};

while ((match = trRegex.exec(html)) !== null) {
    let char = match[1];
    
    // Skip header
    if (char.includes('<b>')) continue;
    
    // Decode basic HTML entities for the char
    char = char.replace(/&amp;/g, '&').replace(/&lt;/g, '<').replace(/&gt;/g, '>');
    // The char may have trailing/leading spaces. Actually, space is the first row!
    // `<tr><td> </td>...`
    if (char !== " ") {
        char = char.trim();
    }
    
    let homoglyphs = match[2].replace(/&amp;/g, '&').replace(/&lt;/g, '<').replace(/&gt;/g, '>');
    // Strip bold tags if any
    homoglyphs = homoglyphs.replace(/<b>.*?<\/b>/g, '').replace(/<\/?b>/g, '');
    
    const hList = homoglyphs.split(' ').map(s => s.trim()).filter(s => s.length > 0);
    
    if (!result[char]) {
        result[char] = [];
    }
    
    for (const h of hList) {
        if (!result[char].includes(h)) {
            result[char].push(h);
        }
    }
}

// In the HTML, 'o' is accidentally written as '0' between 'n' and 'p'
// Let's copy '0' to 'o' if 'o' does not exist
if (!result['o'] && result['0']) {
    result['o'] = [...result['0']];
}

// Duplicate for all lowercase letters to uppercase
for (let i = 97; i <= 122; i++) {
    const lower = String.fromCharCode(i);
    const upper = lower.toUpperCase();
    
    if (result[lower]) {
        if (!result[upper]) {
            result[upper] = [];
        }
        for (const h of result[lower]) {
            if (!result[upper].includes(h)) {
                result[upper].push(h);
            }
        }
    }
}

fs.writeFileSync('homoglyphs.json', JSON.stringify(result, null, 2));
console.log('Saved to homoglyphs.json');
