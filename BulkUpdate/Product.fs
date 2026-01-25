namespace KeepItSimple

open MongoDB.Bson

type Product =
    {
        Id: ObjectId
        Name: string
        Team: string
        ImageUrl: string
        Colour: string
    }

module ProductCollection =
    open MongoDB.Driver

    let loadPage (db: IMongoDatabase) filter page =
        let collection = db.GetCollection<Product>("Product")
        let skipCount = if page > 0 then page - 1 else 0
        let filter =
            match filter with
            | "" -> Builders<Product>.Filter.Empty
            | f ->
                BsonDocument.Parse($"{{ {filter} }}")
                
        let items = collection.Find(filter).Limit(10).Skip(skipCount * 10).ToList()
        List.ofSeq items

    let updateTeam (db: IMongoDatabase) team ids =
        task {
            let objectIds = List.map ObjectId.Parse ids
            let collection = db.GetCollection<Product>("Product")
            let filter = Builders<Product>.Filter.In((fun x -> x.Id), objectIds)
            let update =
                Builders<Product>.Update
                    .Set((fun x -> x.Team), team)

            let! updateResult = collection.UpdateManyAsync(filter, update)
            ()
        }

    let updateColour (db: IMongoDatabase) colour ids =
        task {
            let objectIds = List.map ObjectId.Parse ids
            let collection = db.GetCollection<Product>("Product")
            let filter = Builders<Product>.Filter.In((fun x -> x.Id), objectIds)
            let update =
                Builders<Product>.Update
                    .Set((fun x -> x.Colour), colour)

            let! updateResult = collection.UpdateManyAsync(filter, update)
            ()
        }
