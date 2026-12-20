export interface Show {

  id: number;

  name: string;

  language: string | null;

  genres: string[];

  status: string;

  runtime: number | null;

  rating: {
    average: number | null;
  };

  image: {
    medium: string;
    original: string;
  } | null;

  summary: string | null;

  premiered: string | null;

  officialSite: string | null;

}
export interface SearchResult {
  score: number;
  show: Show;
}
