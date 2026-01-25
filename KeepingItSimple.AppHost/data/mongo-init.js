use('kiss_demo');

console.log(">>>===> Initialising MongoDB collections and indexes from directory: " + __dirname);
console.log(">>>===> If there are issues, look at the README in the data folder for more information");

const fs = require('fs');
const path = require('path');

// Generic folder processor: reads all .json files in a subfolder and inserts into the collection
// Folder name and collection name are the same, so only one parameter is needed
function processFolder(folderName) {
    const folderPath = path.join(__dirname, folderName);
    console.log(`>>>===> Looking for files in: ${folderPath} for collection '${folderName}'`);

    try {
        if (!fs.existsSync(folderPath)) {
            console.log(`>>>===> Directory does not exist: ${folderPath}`);
            return;
        }

        const files = fs.readdirSync(folderPath).filter(f => f.toLowerCase().endsWith('.json'));
        if (files.length === 0) {
            console.log(`>>>===> No .json files found in: ${folderPath}`);
            return;
        }

        console.log(`>>>===> Inserting documents from ${files.length} file(s) into collection '${folderName}'`);
        files.forEach(file => {
            const filePath = path.join(folderPath, file);
            try {
                console.log(`>>>===> Processing file: ${filePath}`);
                // Clear require cache so repeated runs pick up file changes
                try {
                    delete require.cache[require.resolve(filePath)];
                } catch (cacheErr) {
                    // ignore if not cached/resolvable
                }

                const jsonData = require(filePath);
                const bsonDocs = EJSON.deserialize(jsonData);
                const result = db.getCollection(folderName).insertMany(bsonDocs);
                console.log(`>>>===> Inserted ${Array.isArray(bsonDocs) ? bsonDocs.length : 1} doc(s) from ${file}`);
            } catch (fileErr) {
                console.error(`>>>===> Error processing file ${file}:`, fileErr);
            }
        });
    } catch (err) {
        console.error(`>>>===> Error listing directory ${folderPath}:`, err);
    }
}

// Discover all subfolders in __dirname and call processFolder for each
try {
    const entries = fs.readdirSync(__dirname, { withFileTypes: true });
    const dirs = entries
        .filter(e => e.isDirectory())
        .map(e => e.name)
        // skip hidden/system folders if any (optional)
        .filter(name => !name.startsWith('.'));

    if (dirs.length === 0) {
        console.log(`>>>===> No subfolders found in ${__dirname}`);
    } else {
        console.log(`>>>===> Found ${dirs.length} subfolder(s): ${dirs.join(', ')}`);
        dirs.forEach(dir => processFolder(dir));
    }
} catch (err) {
    console.error(">>>===> Error enumerating directories in __dirname:", err);
}

console.log(">>>===> Initialisation completed");
