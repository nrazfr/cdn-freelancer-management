"use client";
import { useEffect, useState } from "react";
import { getFreelancers } from "@/services/freelancerApi";
import { Freelancer } from "@/types/freelancer";
import Pagination from "@/components/Pagination";
import SearchBar from "@/components/SearchBar";
import Link from "next/link";
import {
  PencilSquareIcon,
  ArchiveBoxIcon,
  ArrowUturnUpIcon,
  TrashIcon,
} from "@heroicons/react/24/outline";

// Retrieve the base API URL from environment variables.
const BASE_API_URL = process.env.NEXT_PUBLIC_API_URL || "http://localhost:5228";

interface FreelancerTableProps {
  view: "active" | "archived";
}

export default function FreelancerTable({ view }: FreelancerTableProps) {
  const [freelancers, setFreelancers] = useState<Freelancer[]>([]);
  const [loading, setLoading] = useState(true);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [searchInput, setSearchInput] = useState("");
  const [searchQuery, setSearchQuery] = useState("");

  // Debounce the search input to avoid excessive API calls.
  useEffect(() => {
    const timeout = setTimeout(() => {
      setSearchQuery(searchInput);
    }, 500);
    return () => clearTimeout(timeout);
  }, [searchInput]);

  // Fetch freelancers whenever the page, view, or search query changes.
  useEffect(() => {
    setLoading(true);
    getFreelancers(page, view, searchQuery)
      .then(res => {
        setFreelancers(res.data || []);
        setTotalPages(res.totalPages || 1);
      })
      .catch(console.error)
      .finally(() => setLoading(false));
  }, [page, view, searchQuery]);

  // Helper function to re-fetch the data from the API.
  function refreshData() {
    setLoading(true);
    getFreelancers(page, view, searchQuery)
      .then(res => {
        setFreelancers(res.data || []);
        setTotalPages(res.totalPages || 1);
      })
      .catch(console.error)
      .finally(() => setLoading(false));
  }

  // Handles archiving or unarchiving a freelancer.
  async function handleArchiveToggle(id: number, isArchived: boolean) {
    const endpoint = isArchived ? "unarchive" : "archive";
    await fetch(`${BASE_API_URL}/freelancers/${id}/${endpoint}`, { method: "PATCH" });
    refreshData();
  }

  // Handles deleting a freelancer.
  async function handleDelete(id: number) {
    await fetch(`${BASE_API_URL}/freelancers/${id}`, { method: "DELETE" });
    refreshData();
  }

  if (loading) {
    return <p className="text-center py-4 text-gray-500">Loading freelancers...</p>;
  }

  return (
    <div className="overflow-hidden shadow-xl ring-1 ring-black ring-opacity-5 md:rounded-lg">
      {/* Top controls section */}
      <div className="flex flex-col md:flex-row items-center justify-between space-y-4 md:space-y-0 md:space-x-4 p-4 bg-white dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700">
        <div className="w-full md:w-auto md:max-w-xs">
          <SearchBar value={searchInput} onChange={setSearchInput} />
        </div>
        <div className="flex items-center space-x-4">
          <Link
            href="/freelancers/create"
            className="inline-block px-4 py-2 text-sm font-medium text-white bg-green-600 rounded-md hover:bg-green-700 transition-colors duration-200"
          >
            + Create Freelancer
          </Link>
          <Link
            href={view === "active" ? "/freelancers/archived" : "/freelancers"}
            className="inline-block px-4 py-2 text-sm font-medium text-indigo-600 bg-indigo-100 rounded-md hover:bg-indigo-200 dark:bg-indigo-800 dark:text-white dark:hover:bg-indigo-700 transition-colors duration-200"
          >
            {view === "active" ? "View Archived Freelancers" : "Back to Active Freelancers"}
          </Link>
        </div>
      </div>

      {/* Table section */}
      <table className="min-w-full divide-y divide-gray-300">
        <thead className="bg-gray-50 dark:bg-gray-700">
          <tr>
            <th className="py-3.5 pl-4 pr-3 text-left text-sm font-semibold text-gray-900 dark:text-gray-200 sm:pl-6">Name</th>
            <th className="px-3 py-3.5 text-left text-sm font-semibold text-gray-900 dark:text-gray-200">Username</th>
            <th className="px-3 py-3.5 text-left text-sm font-semibold text-gray-900 dark:text-gray-200">Email</th>
            <th className="px-3 py-3.5 text-left text-sm font-semibold text-gray-900 dark:text-gray-200">Phone</th>
            <th className="px-3 py-3.5 text-left text-sm font-semibold text-gray-900 dark:text-gray-200">Skillsets</th>
            <th className="px-3 py-3.5 text-left text-sm font-semibold text-gray-900 dark:text-gray-200">Hobbies</th>
            <th className="px-3 py-3.5 text-left text-sm font-semibold text-gray-900 dark:text-gray-200">Actions</th>
          </tr>
        </thead>
        <tbody className="divide-y divide-gray-200 bg-white dark:bg-gray-800 dark:divide-gray-700">
          {freelancers.length === 0 ? (
            <tr>
              <td colSpan={7} className="text-center py-6 text-gray-500 dark:text-gray-400">
                No freelancers found.
              </td>
            </tr>
          ) : (
            freelancers.map(f => (
              <tr key={f.id} className="hover:bg-gray-50 dark:hover:bg-gray-700">
                <td className="whitespace-nowrap py-4 pl-4 pr-3 text-sm font-medium text-gray-900 dark:text-gray-200 sm:pl-6">{f.name}</td>
                <td className="whitespace-nowrap px-3 py-4 text-sm text-gray-500 dark:text-gray-400">{f.username}</td>
                <td className="whitespace-nowrap px-3 py-4 text-sm text-gray-500 dark:text-gray-400">{f.email}</td>
                <td className="whitespace-nowrap px-3 py-4 text-sm text-gray-500 dark:text-gray-400">{f.phoneNumber}</td>
                <td className="whitespace-nowrap px-3 py-4 text-sm text-gray-500 dark:text-gray-400">
                  <span className="inline-flex items-center rounded-full bg-indigo-100 px-2.5 py-0.5 text-xs font-medium text-indigo-800">
                    {f.skillsets.join(", ")}
                  </span>
                </td>
                <td className="whitespace-nowrap px-3 py-4 text-sm text-gray-500 dark:text-gray-400">
                  <span className="inline-flex items-center rounded-full bg-green-100 px-2.5 py-0.5 text-xs font-medium text-green-800">
                    {f.hobbies.join(", ")}
                  </span>
                </td>
                <td className="px-4 py-2 space-x-2 flex items-center">
                  <Link
                    href={`/freelancers/${f.id}/edit`}
                    title="Edit"
                    className="text-blue-600 hover:text-blue-800 transition-colors duration-200"
                  >
                    <PencilSquareIcon className="h-5 w-5" />
                  </Link>
                  {f.isArchived ? (
                    <button
                      title="Unarchive"
                      onClick={() => handleArchiveToggle(f.id, true)}
                      className="text-green-600 hover:text-green-800 transition-colors duration-200"
                    >
                      <ArrowUturnUpIcon className="h-5 w-5" />
                    </button>
                  ) : (
                    <button
                      title="Archive"
                      onClick={() => handleArchiveToggle(f.id, false)}
                      className="text-yellow-600 hover:text-yellow-800 transition-colors duration-200"
                    >
                      <ArchiveBoxIcon className="h-5 w-5" />
                    </button>
                  )}
                  <button
                    title="Delete"
                    onClick={() => handleDelete(f.id)}
                    className="text-red-600 hover:text-red-800 transition-colors duration-200"
                  >
                    <TrashIcon className="h-5 w-5" />
                  </button>
                </td>
              </tr>
            ))
          )}
        </tbody>
      </table>

      <Pagination page={page} totalPages={totalPages} onPageChange={setPage} />
    </div>
  );
}
