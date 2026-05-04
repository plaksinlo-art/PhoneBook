using PhoneBook.Models;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        public ObservableCollection<Contact> Contacts { get; private set; }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact _selectedContact;
        public Contact SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public ICommand AddCommand { get; private set; }
        public ICommand DeleteCommand { get; private set; }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => Set(ref _errorMessage, value);
        }

        public MainViewModel()
        {
            Contacts = new ObservableCollection<Contact>();
            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
        }

        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);
        }

        private void AddContact()
        {
            try
            {
                var newContact = new Contact(Name.Trim(), Phone.Trim());

                bool exists = false;
                foreach (var c in Contacts)
                {
                    if (string.Equals(c.Name, newContact.Name, StringComparison.OrdinalIgnoreCase) &&
                        c.Phone == newContact.Phone)
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                {
                    ErrorMessage = "Такой контакт уже существует!";
                    return;
                }

                Contacts.Add(newContact);
                Name = string.Empty;
                Phone = string.Empty;
                ErrorMessage = string.Empty;
            }
            catch (ArgumentException ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private bool CanDeleteContact(Contact contact)
        {
            return contact != null;
        }

        private void DeleteContact(Contact contact)
        {
            if (contact != null && Contacts.Contains(contact))
            {
                Contacts.Remove(contact);
                ErrorMessage = string.Empty;
            }
        }
    }
}