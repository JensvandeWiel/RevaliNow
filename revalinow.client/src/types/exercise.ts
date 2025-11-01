export type ExercisePerDayViewDto = {
  exercisePlanId: number;
  patientId: string;
  exerciseId: number;
  name: string;
  description: string;
  videoUrl: string;
  revalidationDoctorId: string;
  date: string;
  repetitions: number;
  sets: number;
  frequencyPerDay: number;
  notes?: string;
  startDate: string;
  endDate: string;
  frequencyCompletedCount: number;
  isCompleted: boolean;
};

export type PaginatedGetToDoExercisesCurrentDayResponse = {
  items: ExercisePerDayViewDto[];
  currentPage: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
};

export type GetToDoExercisesCurrentDayRequest = {
  pageNumber: number;
  pageSize: number;
};

export type GetAllAssignedExercisesRequest = {
  pageNumber: number;
  pageSize: number;
  status?: string;
};

export type PaginatedGetAllAssignedExercisesResponse = {
  items: ExercisePerDayViewDto[];
  currentPage: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
};
