export type PainIndication = {
  id: string;
  createdAt: string;
  painLevel: number;
  explanation?: string;
  patientId: string;
};

export type PaginatedPainIndicationResponse = {
  items: PainIndication[];
  currentPage: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
};

export type GetPainIndicationsRequest = {
  pageNumber: number;
  pageSize: number;
};
