using Neo4JProjekat.Models;
using Neo4jClient;
using Neo4jClient.Cypher;

namespace Neo4JProjekat.Services;

public class TravellRepository(IGraphClient client)
{
    
    //DESTINACIJA
    public Task<IEnumerable<Destinacije>> SveDestinacijeAsync()
    {
        return client.Cypher
            .Match("(d:Destinacija)")
            .ReturnDistinct(d => d.As<Destinacije>())
            .ResultsAsync;
    }

    public Task<IEnumerable<Destinacije>> PronadjiDestinacijuAsync(int id)
    {
        return client.Cypher
            .Match("(d:Destinacija)")
            .Where("d.id = $id")
            .WithParam("id", id)
            .Return(d => d.As<Destinacije>())
            .ResultsAsync;
    }


    //DOGADJAJ
    public Task<IEnumerable<Dogadjaj>> SviDogadjajiAsync()
    {
        return client.Cypher
            .Match("(d:Dogadjaj)")
            .ReturnDistinct(d => d.As<Dogadjaj>())
            .ResultsAsync;
    }

    public Task<IEnumerable<Dogadjaj>> PronadjiDogadjajAsync(int id)
    {
        return client.Cypher
            .Match("(d:Dogadjaj)")
            .Where("d.id = $id")
            .WithParam("id", id)
            .Return(d => d.As<Dogadjaj>())
            .ResultsAsync;
    }
        

    //MUZEJ
    public Task<IEnumerable<Muzeji>> SviMuzejiAsync()
    {
        return client.Cypher
            .Match("(m:Muzeji)")
            .ReturnDistinct(m => m.As<Muzeji>())
            .ResultsAsync;
    }

    public Task<IEnumerable<Muzeji>> PronadjiMuzejAsync(int id)
    {
        return client.Cypher
            .Match("(m:Muzeji)")
            .Where("m.id = $id")
            .WithParam("id", id)
            .Return(m => m.As<Muzeji>())
            .ResultsAsync;
    }

    //filtriranje muzeja po ceni ulaznice
    public Task<IEnumerable<Muzeji>> FiltriranjePoCeniUlazniceAsync()
    {
        return client.Cypher
            .Match("(m:Muzeji)")
            .Return<Muzeji>("m")
            .OrderBy("m.ulaznica")
            .ResultsAsync;
    }

    //filtriranje muzeja po tipu
    public Task<IEnumerable<Muzeji>> FiltriranjePoTipuAsync()
    {
        return client.Cypher
            .Match("(m:Muzeji)")
            .Return<Muzeji>("m")
            .OrderBy("m.tip")
            .ResultsAsync;
    }


    //PLAZA
    public Task<IEnumerable<Plaza>> SvePlazeAsync()
    {
        return client.Cypher
            .Match("(p:Plaza)")
            .ReturnDistinct(p => p.As<Plaza>())
            .ResultsAsync;
    }

    public Task<IEnumerable<Plaza>> PronadjiPlazuAsync(int id)
    {
        return client.Cypher
            .Match("(p:Plaza)")
            .Where("p.id = $id")
            .WithParam("id", id)
            .Return(p => p.As<Plaza>())
            .ResultsAsync;
    }

    //kombinovano filtriranje 
    public Task<IEnumerable<Plaza>> FiltrirajPlazeAsync(bool? javna, bool? imaSuncobrane, bool? imaUgostiteljskiObjekat, bool? imaLezaljke, bool? imaParking, bool? imaTuseve)
    {
        return client.Cypher
            .Match("(p:Plaza)")
            .Where(@"
                ($javna IS NULL OR p.javna = $javna)
                AND ($imaSuncobrane IS NULL OR p.imaSuncobrane = $imaSuncobrane)
                AND ($imaUgostiteljskiObjekat IS NULL OR p.imaUgostiteljskiObjekat = $imaUgostiteljskiObjekat)
                AND ($imaLezaljke IS NULL OR p.imaLezaljke = $imaLezaljke)
                AND ($imaParking IS NULL OR p.imaParking = $imaParking)
                AND ($imaTuseve IS NULL OR p.imaTuseve = $imaTuseve)
            ")
            .WithParam("javna", javna)
            .WithParam("imaSuncobrane", imaSuncobrane)
            .WithParam("imaUgostiteljskiObjekat", imaUgostiteljskiObjekat)
            .WithParam("imaLezaljke", imaLezaljke)
            .WithParam("imaParking", imaParking)
            .WithParam("imaTuseve", imaTuseve)
            .Return<Plaza>("p")
            .ResultsAsync;
    }


    //ZNAMENITOST
    public Task<IEnumerable<Znamenitosti>> SveZnamenitostiAsync()
    {
        return client.Cypher
            .Match("(z:Znamenitosti)")
            .ReturnDistinct(z => z.As<Znamenitosti>())
            .ResultsAsync;
    }

    public Task<IEnumerable<Znamenitosti>> PronadjiZnamenitostAsync(int id)
    {
        return client.Cypher
            .Match("(z:Znamenitosti)")
            .Where("z.id = $id")
            .WithParam("id", id)
            .Return(z => z.As<Znamenitosti>())
            .ResultsAsync;
    }


    //PONUDA
    public Task<IEnumerable<Ponuda>> SvePonudeAsync()
    {
        return client.Cypher
            .Match("(p:Ponuda)")
            .ReturnDistinct(p => p.As<Ponuda>())
            .ResultsAsync;
    }

    public Task<IEnumerable<Ponuda>> PronadjiPonuduAsync(int id)
    {
        return client.Cypher
            .Match("(p:Ponuda)")
            .Where("p.id = $id")
            .WithParam("id", id)
            .Return(p => p.As<Ponuda>())
            .ResultsAsync;
    }
    public Task<IEnumerable<PonudaDetaljiDTO>> SvePonudeSaDetaljimaAsync()
    {
        return client.Cypher
            .Match("(p:Ponuda)")
            .OptionalMatch("(d:Destinacija)-[:IMA_PONUDU]->(p)")
            .OptionalMatch("(ag:TuristickaAgencija)-[:PROMOVISE]->(p)")
            .With("DISTINCT p, d, ag")
            .Return(() => new PonudaDetaljiDTO
            {
                Id = Return.As<int>("p.id"),
                Naziv = Return.As<string>("p.naziv"),
                Opis = Return.As<string>("p.opis"),
                Cena = Return.As<int>("p.cena"),
                DatumObjavePonude = Return.As<DateTime?>("p.datumObjavePonude"),
                DatumIstekaPonude = Return.As<DateTime?>("p.datumIstekaPonude"),
                SlikaUrl = Return.As<string>("coalesce(p.slikaUrl, d.slikaUrl)"),
                NazivDestinacije = Return.As<string>("d.naziv"),
                DrzavaDestinacije = Return.As<string>("d.drzava"),
                NazivAgencije = Return.As<string>("ag.naziv"),
                OpisAgencije = Return.As<string>("ag.opis"),
                AdresaAgencije = Return.As<string>("ag.adresa"),
                EmailAgencije = Return.As<string>("ag.email"),
                TelefonAgencije = Return.As<string>("ag.telefon"),
                OcenaAgencije = Return.As<int?>("ag.ocena")
            })
            .ResultsAsync;
    }

    public Task<IEnumerable<PonudaDetaljiDTO>> PronadjiPonuduSaDetaljimaAsync(int id)
    {
        return client.Cypher
            .Match("(p:Ponuda)")
            .Where("p.id = $id")
            .WithParam("id", id)
            .OptionalMatch("(d:Destinacija)-[:IMA_PONUDU]->(p)")
            .OptionalMatch("(ag:TuristickaAgencija)-[:PROMOVISE]->(p)")
            .With("DISTINCT p, d, ag")
            .Return(() => new PonudaDetaljiDTO
            {
                Id = Return.As<int>("p.id"),
                Naziv = Return.As<string>("p.naziv"),
                Opis = Return.As<string>("p.opis"),
                Cena = Return.As<int>("p.cena"),
                DatumObjavePonude = Return.As<DateTime?>("p.datumObjavePonude"),
                DatumIstekaPonude = Return.As<DateTime?>("p.datumIstekaPonude"),
                SlikaUrl = Return.As<string>("coalesce(p.slikaUrl, d.slikaUrl)"),
                NazivDestinacije = Return.As<string>("d.naziv"),
                DrzavaDestinacije = Return.As<string>("d.drzava"),
                NazivAgencije = Return.As<string>("ag.naziv"),
                OpisAgencije = Return.As<string>("ag.opis"),
                AdresaAgencije = Return.As<string>("ag.adresa"),
                EmailAgencije = Return.As<string>("ag.email"),
                TelefonAgencije = Return.As<string>("ag.telefon"),
                OcenaAgencije = Return.As<int?>("ag.ocena")
            })
            .ResultsAsync;
    }
    

   //PREFERENCIJE PUTNIKA
    public Task<IEnumerable<PreferencijaPutnika>> SvePreferencijeAsync()
    {
        return client.Cypher
            .Match("(p:PreferencijaPutnika)")
            .ReturnDistinct(p => p.As<PreferencijaPutnika>())
            .ResultsAsync;
    }

    public Task<IEnumerable<PreferencijaPutnika>> PronadjiPreferencijuAsync(int id)
    {
        return client.Cypher
            .Match("(p:PreferencijaPutnika)")
            .Where("p.id = $id")
            .WithParam("id", id)
            .Return(p => p.As<PreferencijaPutnika>())
            .ResultsAsync;
    }
        

    //PUTNIK
    public Task<IEnumerable<Putnik>> SviPutniciAsync()
    {
        return client.Cypher
            .Match("(p:Putnik)")
            .ReturnDistinct(p => p.As<Putnik>())
            .ResultsAsync;
    }

    public Task<IEnumerable<Putnik>> PronadjiPutnikaAsync(int id)
    {
        return client.Cypher
            .Match("(p:Putnik)")
            .Where("p.id = $id")
            .WithParam("id", id)
            .Return(p => p.As<Putnik>())
            .ResultsAsync;
    }
        

    //PUTOVANJE
    public Task<IEnumerable<Putovanje>> SvaPutovanjaAsync()
    {
        return client.Cypher
            .Match("(p:Putovanje)")
            .ReturnDistinct(p => p.As<Putovanje>())
            .ResultsAsync;
    }

    public Task<IEnumerable<Putovanje>> PronadjiPutovanjeAsync(int id)
    {
        return client.Cypher
            .Match("(p:Putovanje)")
            .Where("p.id = $id")
            .WithParam("id", id)
            .Return(p => p.As<Putovanje>())
            .ResultsAsync;
    }
        

    //RESTORAN
    public Task<IEnumerable<Restoran>> SviRestoraniAsync()
    {
        return client.Cypher
            .Match("(r:Restoran)")
            .ReturnDistinct(r => r.As<Restoran>())
            .ResultsAsync;
    }

    public Task<IEnumerable<Restoran>> PronadjiRestoranAsync(int id)
    {
        return client.Cypher
            .Match("(r:Restoran)")
            .Where("r.id = $id")
            .WithParam("id", id)
            .Return(r => r.As<Restoran>())
            .ResultsAsync;
    }

    //filtriranje restorana po tipu kuhinje
    public Task<IEnumerable<Restoran>> FiltriranjePoTipuKuhinjeAsync()
    {
        return client.Cypher
            .Match("(r:Restoran)")
            .Return<Restoran>("r")
            .OrderBy("r.tipKuhinje")
            .ResultsAsync;
    }

    //filtriranje i sortiranje restorana po cenovnom rangu
    public Task<IEnumerable<Restoran>> FiltriranjePoCenovniRangAsync(bool rastuce)
    {
        var upit = client.Cypher
        .Match("(r:Restoran)")
        .Return<Restoran>("r");

        if (rastuce)
        {
            return upit
                .OrderBy(@"CASE r.cenovniRang
                    WHEN 'povoljno' THEN 1
                    WHEN 'srednji' THEN 2
                    WHEN 'skuplje' THEN 3
                    WHEN 'luksuz' THEN 4
                    ELSE 5
                END")
                .ResultsAsync;
        }
        else
        {
            return upit
                .OrderByDescending(@"CASE r.cenovniRang
                    WHEN 'povoljno' THEN 1
                    WHEN 'srednji' THEN 2
                    WHEN 'skuplje' THEN 3
                    WHEN 'luksuz' THEN 4
                    ELSE 5
                END")
                .ResultsAsync;
        }
    }
    
    //sortitanje restorana rastuce i opadajuce po oceni
    public Task<IEnumerable<Restoran>> FiltriranjePoOceniAsync(bool rastuce)
    {
        var upit = client.Cypher
        .Match("(r:Restoran)")
        .Return<Restoran>("r");

        if (rastuce)
        {
            return upit
                .OrderBy("r.ocena")
                .ResultsAsync;
        }
        else
        {
            return upit
                .OrderByDescending("r.ocena")
                .ResultsAsync;
        }
    }


    //REZERVACIJA AKTIVNOSTI
    public Task<IEnumerable<RezervacijaAktivnosti>> SveRezervacijeAktivnostiAsync()
    {
        return client.Cypher
            .Match("(r:RezervacijaAktivnosti)")
            .ReturnDistinct(r => r.As<RezervacijaAktivnosti>())
            .ResultsAsync;
    }

    public Task<IEnumerable<RezervacijaAktivnosti>> PronadjiRezervacijuAktivnostiAsync(int id)
    {
        return client.Cypher
            .Match("(pr:RezervacijaAktivnosti)")
            .Where("pr.id = $id")
            .WithParam("id", id)
            .Return(pr => pr.As<RezervacijaAktivnosti>())
            .ResultsAsync;
    }


   //REZERVACIJA PUTOVANJA
    public Task<IEnumerable<RezervacijaPutovanja>> SveRezervacijePutovanjaAsync()
    {
        return client.Cypher
            .Match("(r:RezervacijaPutovanja)")
            .ReturnDistinct(r => r.As<RezervacijaPutovanja>())
            .ResultsAsync;
    }

    public Task<IEnumerable<RezervacijaPutovanja>> PronadjiRezervacijuPutovanjaAsync(int id)
    {
        return client.Cypher
            .Match("(rp:RezervacijaPutovanja)")
            .Where("rp.id = $id")
            .WithParam("id", id)
            .Return(rp => rp.As<RezervacijaPutovanja>())
            .ResultsAsync;
    }


    //TURISTICKA AGENCIJA
    public Task<IEnumerable<TuristickaAgencija>> SveTuristickeAgencijeAsync()
    {
        return client.Cypher
            .Match("(ta:TuristickaAgencija)")
            .ReturnDistinct(ta => ta.As<TuristickaAgencija>())
            .ResultsAsync;
    }

    public Task<IEnumerable<TuristickaAgencija>> PronadjiTuristickuAgencijuAsync(int id)
    {
        return client.Cypher
            .Match("(t:TuristickaAgencija)")
            .Where("t.id = $id")
            .WithParam("id", id)
            .Return(t => t.As<TuristickaAgencija>())
            .ResultsAsync;
    }

    
}