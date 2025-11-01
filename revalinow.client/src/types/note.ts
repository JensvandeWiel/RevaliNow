export interface NoteDTO {
    id: number;
    createdAt: string;
    content: string;
}

export type PaginatedGetAllNotesResponse = {
  items: NoteDTO[];
  currentPage: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
};
